using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BepInEx.Configuration;
using RoR2;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        readonly HashSet<string> favorites = new HashSet<string>();
        readonly List<string> recent = new List<string>();
        ConfigEntry<string> savedFavorites, savedRecent;
        static readonly string[] pages = { "物品", "收藏", "最近", "装备", "预设" };
        static readonly string[] orders = { "颜色", "名称", "数量" };
        int page, order;
        ItemDef editing, hovered, lastTip;
        string target, error, tip;
        bool focusTarget;
        GUIStyle details;

        void InitLibrary()
        {
            savedFavorites = Config.Bind("Library","Favorites","","收藏物品内部名");
            savedRecent = Config.Bind("Library","Recent","","最近编辑的物品，最新在前");
            foreach (var key in savedFavorites.Value.Split('|'))
                if (key.Length>0) favorites.Add(key);
            foreach (var key in savedRecent.Value.Split('|'))
                if (key.Length>0 && !recent.Contains(key) && recent.Count<30) recent.Add(key);
        }

        void Record(string key)
        {
            recent.Remove(key);
            recent.Insert(0,key);
            if (recent.Count>30) recent.RemoveAt(30);
            savedRecent.Value = string.Join("|",recent);
        }

        void DrawLibraryBar()
        {
            for (int i=0;i<pages.Length;i++)
                if (Button(new Rect(16+i*60,88,56,30),pages[i],page==i) && page!=i)
                {
                    page=i;
                    message="";
                    if (page==4) { exchange=false; ReloadPresets(); }
                    scroll=Vector2.zero;
                }
            if (Button(new Rect(322,88,78,30),"撤销",false,CanUndo())) Undo();
            if (page>=3) return;
            if (Button(new Rect(408,88,86,30),"清空"))
            {
                pending=Clearable();
                if (pending.Count==0) { pending=null; message="没有可清空的物品"; }
            }
            if (page==2)
                Label(new Rect(504,88,160,30),"最近编辑优先",14,Muted,TextAnchor.MiddleRight);
            else if (Button(new Rect(504,88,160,30),"排序   "+orders[order]+"   >"))
            {
                order=(order+1)%orders.Length;
                scroll=Vector2.zero;
            }
        }

        int CompareVisible(ItemDef a,ItemDef b)
        {
            int result;
            if (page==2) result=recent.IndexOf(a.name).CompareTo(recent.IndexOf(b.name));
            else if (order==1) result=StringComparer.CurrentCultureIgnoreCase.Compare(
                Language.GetString(a.nameToken),Language.GetString(b.nameToken));
            else result=inventory.GetItemCountPermanent(b).CompareTo(inventory.GetItemCountPermanent(a));
            return result==0 ? CompareItems(a,b) : result;
        }

        void DrawEntry(ItemDef def,float y,int count,Color color)
        {
            var star=new Rect(4,y+3,30,34);
            bool saved=favorites.Contains(def.name);
            Label(star,saved ? "★" : "☆",20,saved ? Gold : Muted,TextAnchor.MiddleCenter);
            if (GUI.Button(star,GUIContent.none,GUIStyle.none))
            {
                if (!favorites.Remove(def.name)) favorites.Add(def.name);
                savedFavorites.Value=string.Join("|",favorites);
            }
            ItemTitle(new Rect(76,y,156,40),Language.GetString(def.nameToken),15,color);
            if (new Rect(35,y,197,40).Contains(Event.current.mousePosition)) hovered=def;
            if (Button(new Rect(234,y+4,74,32),count.ToString()))
            {
                editing=def;
                target=count.ToString();
                error="";
                focusTarget=true;
            }
        }

        void DrawTarget()
        {
            Fill(new Rect(140,158,400,194),Ink);
            Fill(new Rect(140,158,400,2),Mint);
            Label(new Rect(160,170,360,30),Language.GetString(editing.nameToken),18,colors[Group(editing.tier)]);
            Label(new Rect(160,208,110,34),"目标永久层数",15,Muted);
            GUI.SetNextControlName("target");
            target=GUI.TextField(new Rect(278,208,242,34),target,10,field);
            if (focusTarget) { GUI.FocusControl("target"); focusTarget=false; }
            Label(new Rect(160,246,360,32),error.Length==0 ? "输入 0 可移除此物品的全部永久层数" : error,14,Gold);
            bool enter=Event.current.type==EventType.KeyDown &&
                (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter);
            if (enter) Event.current.Use();
            if (Button(new Rect(160,292,172,40),"取消")) { editing=null; return; }
            if (Button(new Rect(348,292,172,40),"应用",true) || enter)
            {
                if (!int.TryParse(target,out int value) || value<0) { error="请输入有效的非负整数"; return; }
                int delta=value-inventory.GetItemCountPermanent(editing);
                if (delta>0 && !CanAddItem(editing)) { error="本局无法增加该物品"; return; }
                Change(editing,delta);
                editing=null;
            }
        }

        void DrawTip()
        {
            if (!hovered || Event.current.type!=EventType.Repaint) return;
            if (details==null) details=new GUIStyle(text) { wordWrap=true, fontSize=15,
                alignment=TextAnchor.UpperLeft,richText=false };
            if (lastTip!=hovered)
            {
                lastTip=hovered;
                string raw=Language.GetString(hovered.descriptionToken);
                if (string.IsNullOrEmpty(raw) || raw==hovered.descriptionToken)
                    raw=Language.GetString(hovered.pickupToken);
                tip=Regex.Replace(raw ?? "",@"</?[a-zA-Z][^>]*>","");
            }
            var pos=Event.current.mousePosition;
            float height=Mathf.Min(440,details.CalcHeight(new GUIContent(tip),320)+54);
            float x=Mathf.Min(pos.x+18,334), y=Mathf.Clamp(pos.y-24,6,504-height);
            Fill(new Rect(x,y,340,height),Ink);
            var color=colors[Group(hovered.tier)];
            Fill(new Rect(x,y,340,2),color);
            ItemTitle(new Rect(x+10,y+4,320,34),Language.GetString(hovered.nameToken),17,color);
            details.normal.textColor=Color.white;
            GUI.Label(new Rect(x+10,y+38,320,height-42),tip,details);
        }
    }
}
