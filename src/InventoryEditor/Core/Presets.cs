using static InventoryEditor.PresetRules;
using System;
using System.Collections.Generic;
using System.IO;
using Path = System.IO.Path;
using BepInEx;
using RoR2;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        readonly List<Preset> presets=new List<Preset>();
        static readonly string[] modes={"覆盖","叠加","补足"};
        static string Root => Path.Combine(Paths.ConfigPath,"InventoryEditor");
        static string Folder(bool exchange) => Path.Combine(Root,exchange ? "Exchange" : "Presets");
        int mode;
        bool exchange;
        Preset draft, confirm;
        bool deleting;
        string presetQuery="", draftQuery="";

        static void WritePreset(Preset p,string path)
        {
            Validate(p);
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                File.WriteAllText(temp,JsonUtility.ToJson(p,true));
                if (File.Exists(path)) File.Replace(temp,path,null);
                else File.Move(temp,path);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        void ReloadPresets()
        {
            presets.Clear();
            scroll=Vector2.zero;
            int skipped=0;
            try
            {
                Directory.CreateDirectory(Folder(true));
                Directory.CreateDirectory(Folder(false));
                foreach (string file in Directory.GetFiles(Folder(exchange),"*.json"))
                {
                    try
                    {
                        if (new FileInfo(file).Length>1048576) throw new InvalidDataException("文件过大");
                        var p=JsonUtility.FromJson<Preset>(File.ReadAllText(file));
                        Validate(p);
                        p.path=file;
                        presets.Add(p);
                    }
                    catch (Exception ex) { skipped++; Logger.LogWarning(file+" "+ex.Message); }
                }
                presets.Sort((a,b)=>string.Compare(a.name,b.name,StringComparison.CurrentCultureIgnoreCase));
                if (skipped>0) message="已跳过 "+skipped+" 个无效文件，详情见日志";
            }
            catch (Exception ex) { message="无法读取预设目录"; Logger.LogWarning(ex); }
        }

        void Store(Preset p,bool export)
        {
            string path=export ? null : p.path;
            if (!export)
            {
                bool restore=exchange;
                try
                {
                    if (restore) { exchange=false; ReloadPresets(); }
                    if (presets.Exists(x=>x.path!=path &&
                        string.Equals(x.name,p.name,StringComparison.OrdinalIgnoreCase)))
                    { message="名称重复，请重命名"; return; }
                }
                finally { if (restore) { exchange=true; ReloadPresets(); } }
            }
            if (path==null) path=Path.Combine(Folder(export),Guid.NewGuid().ToString("N")+".json");
            WritePreset(p,path);
            message=export ? "已导出到 Exchange，文件名："+Path.GetFileName(path).Substring(0,8)+"…" : "已保存 "+p.name;
            if (!export)
            {
                draft=null;
                exchange=false;
                presetQuery="";
                ReloadPresets();
            }
        }

        string ActiveName()
        {
            var index=inventory.currentEquipmentIndex;
            if (index==EquipmentIndex.None) return "";
            var def=EquipmentCatalog.GetEquipmentDef(index);
            return def ? def.name : "";
        }

        Preset Capture(bool empty)
        {
            var p=new Preset {version=1,name="",items=new List<StackEntry>(),equipment=""};
            if (!empty)
            {
                foreach (var pair in Clearable())
                    p.items.Add(new StackEntry {id=pair.Key.name,count=pair.Value});
                p.equipment=ActiveName();
            }
            return p;
        }

        void LoadPreset(Preset p)
        {
            if (!Valid()) return;
            Validate(p);
            var before=new Dictionary<ItemDef,int>();
            var plan=new Dictionary<ItemDef,int>();
            var available=new Dictionary<string,ItemDef>();
            foreach (var def in items)
            {
                if (!def || def.hidden || !def.canRemove) continue;
                available[def.name]=def;
                int count=inventory.GetItemCountPermanent(def);
                before[def]=count;
                if (mode==0 && count>0) plan[def]=0;
            }
            foreach (var entry in p.items)
            {
                if (!available.TryGetValue(entry.id,out var def))
                { message="本局无法编辑 "+entry.id; return; }
                int n=Desired(before[def],entry.count,mode);
                if (n>before[def] && !CanAddItem(def))
                { message="本局无法增加 "+entry.id; return; }
                plan[def]=n;
            }
            var loc=inventory.activeEquipmentLocation;
            var old=inventory.currentEquipmentIndex;
            var next=old;
            if (!string.IsNullOrEmpty(p.equipment) && p.equipment!=ActiveName())
            {
                for (int i=0;i<EquipmentCatalog.equipmentCount;i++)
                {
                    var def=EquipmentCatalog.GetEquipmentDef((EquipmentIndex)i);
                    if (def && def.name==p.equipment && def.canDrop && !def.isConsumed &&
                        run.IsEquipmentAvailable(def.equipmentIndex)) { next=def.equipmentIndex; break; }
                }
                if (next==old || loc.slot>=inventory.equipmentSlotCount)
                { message="本局无法装备 "+p.equipment; return; }
            }

            // Keep the complete pre-edit snapshot until both item and equipment writes finish.
            var previous=undo;
            try
            {
                foreach (var pair in plan)
                {
                    int remove=inventory.GetItemCountPermanent(pair.Key)-pair.Value;
                    if (remove>0) inventory.RemoveItemPermanent(pair.Key,remove);
                }
                foreach (var pair in plan)
                {
                    int add=pair.Value-inventory.GetItemCountPermanent(pair.Key);
                    if (add>0) inventory.GiveItemPermanent(pair.Key,add);
                }
                if (old!=next) inventory.SetEquipmentIndex(next,loc);
            }
            finally
            {
                SaveEdit(before);
                if (old!=inventory.currentEquipmentIndex)
                {
                    if (undo==previous) undo=new Edit {run=run,stage=stage,bag=inventory};
                    undo.equipment=true;
                    undo.location=loc;
                    undo.oldIndex=old;
                    undo.newIndex=inventory.currentEquipmentIndex;
                }
            }
            message=!Unchanged(plan) || inventory.currentEquipmentIndex!=next ? "仅部分生效，请核对背包" :
                undo==previous ? "背包无需调整" : "已加载 "+p.name+"，可撤销";
        }
    }
}
