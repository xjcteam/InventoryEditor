using System;
using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        string gearQuery="";
        readonly List<EquipmentDef> equipment=new List<EquipmentDef>();

        void DrawEquipment()
        {
            var current=inventory.currentEquipmentIndex;
            var active=current==EquipmentIndex.None ? null : EquipmentCatalog.GetEquipmentDef(current);
            Label(new Rect(16,124,648,32),"当前装备    "+(active ? Language.GetString(active.nameToken) : "无"),16,Mint);
            equipment.Clear();
            for (int i=0;i<EquipmentCatalog.equipmentCount;i++)
            {
                var def=EquipmentCatalog.GetEquipmentDef((EquipmentIndex)i);
                if (!def || !def.canDrop || def.isConsumed || !run.IsEquipmentAvailable(def.equipmentIndex)) continue;
                if (Matches(def.nameToken,def.name,gearQuery)) equipment.Add(def);
            }
            scroll=GUI.BeginScrollView(new Rect(16,164,650,308),scroll,new Rect(0,0,630,equipment.Count*62));
            try
            {
                int first=Mathf.Max(0,(int)(scroll.y/62));
                for (int i=first;i<Math.Min(equipment.Count,first+6);i++)
                {
                    var def=equipment[i];
                    int y=i*62;
                    bool selected=current==def.equipmentIndex;
                    Fill(new Rect(0,y,630,58),selected ? Raised : Row);
                    DrawIcon(def,new Rect(8,y+6,46,46));
                    ItemTitle(new Rect(64,y+2,444,27),Language.GetString(def.nameToken),16,
                        def.isLunar ? colors[5] : def.isBoss ? Gold : Color.white);
                    Label(new Rect(64,y+28,444,26),Language.GetString(def.pickupToken),14,Muted);
                    if (Button(new Rect(518,y+10,102,38),selected ? "已装备" : "装备",!selected,!selected))
                        Equip(def);
                }
            }
            finally { GUI.EndScrollView(); }
            if (equipment.Count==0) Label(new Rect(16,260,648,48),"没有匹配的装备",16,Muted,TextAnchor.MiddleCenter);
            Label(new Rect(16,479,180,30),"主动装备   /   "+equipment.Count+" 项",14,Muted);
            Label(new Rect(198,479,466,30),message,14,Mint,TextAnchor.MiddleRight);
        }
    }
}
