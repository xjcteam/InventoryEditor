using static InventoryEditor.PresetRules;
using System;
using System.Collections.Generic;
using System.IO;
using RoR2;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        readonly List<string> draftKeys=new List<string>();
        readonly Dictionary<string,ItemDef> draftDefs=new Dictionary<string,ItemDef>();
        readonly Dictionary<string,int> draftCounts=new Dictionary<string,int>();
        Vector2 draftScroll;

        void BeginDraft(Preset source)
        {
            draft=new Preset {version=1,name=source.name,equipment=source.equipment,path=exchange ? null : source.path};
            draftQuery=message="";
            draftScroll=Vector2.zero;
            draftKeys.Clear();
            draftDefs.Clear();
            draftCounts.Clear();
            foreach (var entry in source.items)
            {
                draftKeys.Add(entry.id);
                draftCounts[entry.id]=entry.count;
            }
            foreach (var def in items)
            {
                if (!def || !def.canRemove || def.hidden) continue;
                draftDefs[def.name]=def;
                if (!draftCounts.ContainsKey(def.name))
                {
                    draftKeys.Add(def.name);
                    draftCounts.Add(def.name,0);
                }
            }
        }

        void DrawDraft()
        {
            Fill(new Rect(0,0,680,510),Ink);
            Label(new Rect(16,10,90,34),"预设名称",16,Mint);
            draft.name=GUI.TextField(new Rect(106,10,342,34),draft.name,40,field);
            if (Button(new Rect(456,10,96,34),"取消")) { draft=null; message=""; return; }
            if (Button(new Rect(560,10,104,34),"保存",true))
            {
                draft.name=draft.name.Trim();
                draft.items=new List<StackEntry>();
                foreach (var key in draftKeys)
                    if (draftCounts[key]>0) draft.items.Add(new StackEntry {id=key,count=draftCounts[key]});
                Store(draft,false);
                return;
            }
            Label(new Rect(16,52,335,32),"装备   "+(string.IsNullOrEmpty(draft.equipment)?"不更换":draft.equipment),15,Muted);
            if (Button(new Rect(354,52,174,32),"使用当前装备")) draft.equipment=ActiveName();
            if (Button(new Rect(536,52,128,32),"不更换装备")) draft.equipment="";
            Label(new Rect(16,92,88,32),"搜索物品",15,Muted);
            string filter=GUI.TextField(new Rect(106,92,558,32),draftQuery,64,field);
            if (filter!=draftQuery) draftScroll=Vector2.zero;
            draftQuery=filter;
            var visible=new List<string>();
            foreach (var key in draftKeys)
            {
                if (filter.Length==0 || key.IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0 ||
                    (draftDefs.TryGetValue(key,out var d) &&
                     Matches(d.nameToken,key,filter)))
                    visible.Add(key);
            }
            draftScroll=GUI.BeginScrollView(new Rect(16,134,650,330),draftScroll,new Rect(0,0,630,visible.Count*42));
            try
            {
                int first=Mathf.Max(0,(int)(draftScroll.y/42));
                for (int i=first;i<Math.Min(visible.Count,first+9);i++)
                {
                    var key=visible[i];
                    int y=i*42;
                    int n=draftCounts[key];
                    Fill(new Rect(0,y,630,38),Row);
                    if (draftDefs.TryGetValue(key,out var def))
                    {
                        DrawIcon(def,new Rect(4,y+2,34,34));
                        ItemTitle(new Rect(46,y,252,38),Language.GetString(def.nameToken),15,colors[Group(def.tier)]);
                    }
                    else Label(new Rect(6,y,292,38),"不可用   "+key,14,Gold);
                    if (Button(new Rect(298,y+3,64,32),"清零",false,n>0)) n=0;
                    if (Button(new Rect(368,y+3,46,32),"-1",false,n>0)) n--;
                    string input=GUI.TextField(new Rect(420,y+3,90,32),n==0?"":n.ToString(),10,field);
                    if (input=="") n=0;
                    else if (int.TryParse(input,out var parsed) && parsed>=0) n=parsed;
                    if (Button(new Rect(516,y+3,48,32),"+1",false,n<int.MaxValue)) n++;
                    if (Button(new Rect(570,y+3,56,32),"+10",false,n<=int.MaxValue-10)) n+=10;
                    draftCounts[key]=n;
                }
            }
            finally { GUI.EndScrollView(); }
            Label(new Rect(16,470,648,32),message==""?"留空或输入 0 即移除。编辑预设不会改变背包。":message,15,Gold);
        }

        void DrawPresetConfirmation()
        {
            Fill(new Rect(80,146,520,216),Ink);
            Fill(new Rect(80,146,520,2),Gold);
            Label(new Rect(100,162,480,32),(deleting?"删除预设   ":modes[mode]+"加载   ")+confirm.name,18,Gold);
            string summary=deleting?"删除后无法撤销。":mode==0?"未列出的可编辑永久物品将被清除。":
                mode==1?"在当前层数上增加预设数量。":"只把不足的物品补到预设数量。";
            Label(new Rect(100,204,480,36),summary,16,Color.white);
            if (!deleting) Label(new Rect(100,246,480,32),string.IsNullOrEmpty(confirm.equipment)?
                "保留当前装备":"替换当前装备为 "+confirm.equipment,15,Muted);
            if (Button(new Rect(100,298,230,42),"取消")) { confirm=null; return; }
            if (Button(new Rect(350,298,230,42),deleting?"确认删除":"确认加载",!deleting))
            {
                var p=confirm;
                confirm=null;
                if (deleting) { File.Delete(p.path); message="已删除 "+p.name; ReloadPresets(); }
                else LoadPreset(p);
            }
        }

        void DrawPresets()
        {
            if (Button(new Rect(16,124,94,32),"新建")) BeginDraft(Capture(true));
            if (Button(new Rect(116,124,132,32),"保存当前背包",true)) BeginDraft(Capture(false));
            if (Button(new Rect(254,124,114,32),exchange?"返回预设":"导入 JSON"))
            {
                exchange=!exchange;
                message=exchange?"将 JSON 放入 Exchange 后点击刷新":"";
                presetQuery="";
                ReloadPresets();
            }
            if (Button(new Rect(374,124,74,32),"刷新")) { message=""; ReloadPresets(); }
            if (!exchange && Button(new Rect(456,124,208,32),"加载模式    "+modes[mode]+"   >"))
                mode=(mode+1)%3;
            var visible=presets.FindAll(p=>p.name.IndexOf(presetQuery,StringComparison.OrdinalIgnoreCase)>=0);
            scroll=GUI.BeginScrollView(new Rect(16,164,650,308),scroll,new Rect(0,0,630,visible.Count*62));
            try
            {
                int first=Mathf.Max(0,(int)(scroll.y/62));
                for (int i=first;i<Math.Min(visible.Count,first+6);i++)
                {
                    var p=visible[i];
                    int y=i*62;
                    Fill(new Rect(0,y,630,58),Row);
                    Label(new Rect(10,y+2,306,28),p.name,16,Color.white);
                    Label(new Rect(10,y+30,306,24),p.items.Count+" 种物品   "+
                        (string.IsNullOrEmpty(p.equipment)?"保留装备":p.equipment),14,Muted);
                    if (exchange)
                    {
                        if (Button(new Rect(444,y+10,176,38),"预览并导入",true)) BeginDraft(p);
                        continue;
                    }
                    if (Button(new Rect(318,y+10,70,38),"加载",true)) { deleting=false; confirm=p; }
                    if (Button(new Rect(394,y+10,70,38),"编辑")) BeginDraft(p);
                    if (Button(new Rect(470,y+10,70,38),"导出")) Store(p,true);
                    if (Button(new Rect(546,y+10,74,38),"删除")) { deleting=true; confirm=p; }
                }
            }
            finally { GUI.EndScrollView(); }
            if (visible.Count==0) Label(new Rect(16,258,648,48),exchange?"Exchange 中没有匹配的 JSON 文件":
                "暂无匹配预设，可新建或保存当前背包",16,Muted,TextAnchor.MiddleCenter);
            Label(new Rect(16,477,648,32),message,14,Mint);
        }

        void PresetUI()
        {
            try
            {
                if (draft!=null) DrawDraft();
                else if (confirm!=null) DrawPresetConfirmation();
                else DrawPresets();
            }
            catch (InvalidDataException ex) { message=ex.Message; }
            catch (OverflowException) { message="叠加后数量超出范围，未加载"; }
            catch (IOException ex) { message="读写预设失败"; Logger.LogWarning(ex); }
            catch (UnauthorizedAccessException ex) { message="无权访问预设目录"; Logger.LogWarning(ex); }
        }
    }
}
