using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        sealed class Edit
        {
            public Run run;
            public Stage stage;
            public Inventory bag;
            public NetworkUser owner;
            public Dictionary<ItemDef,int> before = new Dictionary<ItemDef,int>();
            public Dictionary<ItemDef,int> after = new Dictionary<ItemDef,int>();
            public bool equipment;
            public EquipmentLocation location;
            public EquipmentIndex oldIndex, newIndex;
        }

        readonly Dictionary<Inventory,Edit> history = new Dictionary<Inventory,Edit>();
        readonly List<Inventory> expired = new List<Inventory>();
        Edit undo
        {
            get => inventory && history.TryGetValue(inventory,out var value) ? value : null;
            set
            {
                if (value==null) history.Remove(inventory);
                else { value.owner=selected; history[inventory]=value; }
            }
        }

        void PruneHistory()
        {
            if (history.Count==0) return;
            if (!HasAccess()) { history.Clear(); return; }
            expired.Clear();
            foreach (var pair in history)
            {
                var edit=pair.Value;
                if (!edit.run || !edit.stage || !edit.bag || edit.run!=Run.instance ||
                    edit.stage!=Stage.instance || (!RoR2Application.isInSinglePlayer &&
                    PlayerBag(edit.owner)!=edit.bag)) expired.Add(pair.Key);
            }
            foreach (var bag in expired) history.Remove(bag);
            expired.Clear();
        }
        Dictionary<ItemDef,int> pending;
        bool Valid() => inventory && run && stage && run==Run.instance && stage==Stage.instance && Current()==inventory;
        bool CanUndo() => undo!=null && undo.owner==selected && stage && undo.run==run && undo.stage==stage && stage==Stage.instance && undo.bag==inventory;

        Dictionary<ItemDef,int> Clearable()
        {
            var counts=new Dictionary<ItemDef,int>();
            foreach (var def in items)
            {
                if (!def || def.hidden || !def.canRemove) continue;
                int n=inventory.GetItemCountPermanent(def);
                if (n>0) counts.Add(def,n);
            }
            return counts;
        }

        bool Unchanged(Dictionary<ItemDef,int> counts)
        {
            foreach (var pair in counts)
                if (!pair.Key || inventory.GetItemCountPermanent(pair.Key)!=pair.Value) return false;
            return true;
        }

        void SaveEdit(Dictionary<ItemDef,int> counts)
        {
            var change=new Edit { run=run,stage=stage, bag=inventory };
            foreach (var pair in counts)
            {
                int n=inventory.GetItemCountPermanent(pair.Key);
                if (n==pair.Value) continue;
                change.before.Add(pair.Key,pair.Value);
                change.after.Add(pair.Key,n);
            }
            if (change.before.Count>0) undo=change;
        }

        void ClearItems()
        {
            var counts=pending;
            pending=null;
            if (!Valid() || !Unchanged(counts) || Clearable().Count!=counts.Count)
            {
                message="背包已变化，请重新确认";
                return;
            }
            foreach (var pair in counts)
            {
                int n=inventory.GetItemCountPermanent(pair.Key);
                if (n>0) inventory.RemoveItemPermanent(pair.Key,n);
            }
            SaveEdit(counts);
            message=Clearable().Count==0 ? "已清空可移除的永久物品" : "部分物品未能移除";
        }

        void Equip(EquipmentDef def)
        {
            if (!Valid() || !run.IsEquipmentAvailable(def.equipmentIndex)) return;
            var loc=inventory.activeEquipmentLocation;
            if (loc.slot>=inventory.equipmentSlotCount) { message="当前没有可用装备槽"; return; }
            var old=inventory.currentEquipmentIndex;
            if (old==def.equipmentIndex) return;
            inventory.SetEquipmentIndex(def.equipmentIndex,loc);
            var actual=inventory.currentEquipmentIndex;
            if (actual!=old)
                undo=new Edit { run=run,stage=stage,bag=inventory,equipment=true,location=loc,oldIndex=old,newIndex=actual };
            message=actual==def.equipmentIndex ? "已装备 "+Language.GetString(def.nameToken) : "未能装备";
        }

        void Undo()
        {
            if (!Valid() || !CanUndo()) return;
            var change=undo;
            if (!Unchanged(change.after)) { message="相关物品层数已变化，未撤销"; return; }
            if (change.equipment)
            {
                var loc=inventory.activeEquipmentLocation;
                if (loc.slot!=change.location.slot || loc.set!=change.location.set ||
                    inventory.currentEquipmentIndex!=change.newIndex)
                {
                    message="装备或槽位已变化，未撤销";
                    return;
                }
                inventory.SetEquipmentIndex(change.oldIndex,loc);
                if (inventory.currentEquipmentIndex!=change.oldIndex) { message="装备未能恢复"; return; }
            }
            if (change.before.Count>0)
            {
                foreach (var pair in change.before)
                {
                    int diff=pair.Value-inventory.GetItemCountPermanent(pair.Key);
                    if (diff>0) inventory.GiveItemPermanent(pair.Key,diff);
                    if (diff<0) inventory.RemoveItemPermanent(pair.Key,-diff);
                }
                if (!Unchanged(change.before)) { undo=null; message="受游戏机制影响，仅部分恢复"; return; }
            }
            undo=null;
            message="已撤销上一次操作";
        }

        void DrawClear()
        {
            Fill(new Rect(108,158,464,194),Ink);
            Fill(new Rect(108,158,464,2),Gold);
            Label(new Rect(128,172,424,34),"清空 "+pending.Count+" 种物品？",20,Gold);
            Label(new Rect(128,210,424,30),"范围包含筛选外的所有可移除永久物品。",16,Color.white);
            Label(new Rect(128,244,424,30),"保留装备、临时层数、隐藏及不可移除物品。",15,Muted);
            if (Button(new Rect(128,292,204,40),"取消",true)) pending=null;
            else if (Button(new Rect(344,292,208,40),"确认清空")) ClearItems();
        }
    }
}
