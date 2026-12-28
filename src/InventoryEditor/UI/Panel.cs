using System;
using System.Collections.Generic;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        static readonly Color Ink = new Color32(17, 24, 36, 255);
        static readonly Color Row = new Color32(32, 44, 61, 175);
        static readonly Color Raised = new Color32(47, 62, 82, 255);
        static readonly Color Mint = new Color32(110, 234, 199, 255);
        static readonly Color Muted = new Color32(181, 199, 217, 255);
        static readonly Color Gold = new Color32(255, 201, 107, 255);
        readonly List<ItemDef> matches = new List<ItemDef>();
        GUIStyle text, field;

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        void Label(Rect r, string value, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            text.fontSize = size;
            text.alignment = align;
            text.normal.textColor = color;
            GUI.Label(r, value, text);
        }

        void ItemTitle(Rect r,string value,int size,Color color)
        {
            var content=new GUIContent(value);
            text.fontSize=size;
            float width=text.CalcSize(content).x;
            if (width<=r.width) { Label(r,value,size,color); return; }
            text.wordWrap=true;
            text.alignment=TextAnchor.MiddleLeft;
            text.normal.textColor=color;
            while (text.fontSize>11 && text.CalcHeight(content,r.width)>r.height) text.fontSize--;
            GUI.Label(r,content,text);
            text.wordWrap=false;
        }

        bool Button(Rect r, string value, bool active = false, bool enabled = true)
        {
            bool hover = enabled && r.Contains(Event.current.mousePosition);
            Fill(r, active ? (hover ? Color.white : Mint) : hover ? Raised : Row);
            if (hover) Fill(new Rect(r.x, r.yMax - 2, r.width, 2), Mint);
            Label(r, value, 14, !enabled ? Color.gray : active ? Ink : Color.white, TextAnchor.MiddleCenter);
            return enabled && GUI.Button(r, GUIContent.none, GUIStyle.none);
        }


        readonly Dictionary<UnityEngine.Object,AsyncOperationHandle<Sprite>> icons =
            new Dictionary<UnityEngine.Object,AsyncOperationHandle<Sprite>>();
        static readonly string[] tabs = { "全部","白色","绿色","红色","黄色","月球","虚空","其他" };
        static readonly Color[] colors = { Mint, Color.white, new Color32(137,239,139,255),
            new Color32(255,125,115,255), Gold, new Color32(126,193,255,255),
            new Color32(214,155,255,255), Muted };
        static readonly int[] steps = { -int.MaxValue,-10,-1,1,10,100 };
        static readonly string[] captions = { "-ALL","-10","-1","+1","+10","+100" };
        int tab;

        static int Group(ItemTier tier)
        {
            switch (tier)
            {
                case ItemTier.Tier1: return 1;
                case ItemTier.Tier2: return 2;
                case ItemTier.Tier3: return 3;
                case ItemTier.Boss: return 4;
                case ItemTier.Lunar: return 5;
                case ItemTier.VoidTier1: case ItemTier.VoidTier2:
                case ItemTier.VoidTier3: case ItemTier.VoidBoss: return 6;
                default: return 7;
            }
        }

        void ReleaseIcons()
        {
            foreach (var handle in icons.Values)
                if (handle.IsValid()) Addressables.Release(handle);
            icons.Clear();
        }

        Sprite Icon(UnityEngine.Object def)
        {
            var item = def as ItemDef;
            var sprite = item ? item.GetIcon() : ((EquipmentDef)def).GetIcon();
            if (sprite) return sprite;
            if (!icons.TryGetValue(def, out var handle))
            {
                var reference = item ? item.GetIconReference() : ((EquipmentDef)def).GetIconReference();
                if (reference == null || !reference.RuntimeKeyIsValid()) return null;
                handle = Addressables.LoadAssetAsync<Sprite>(reference.RuntimeKey);
                icons.Add(def, handle);
            }
            return handle.IsValid() && handle.Status == AsyncOperationStatus.Succeeded ? handle.Result : null;
        }

        void DrawIcon(UnityEngine.Object def, Rect rect)
        {
            var icon = Icon(def);
            if (icon && icon.texture)
            {
                var tex = icon.texture;
                var uv = icon.rect;
                GUI.DrawTextureWithTexCoords(rect, tex,
                    new Rect(uv.x/tex.width,uv.y/tex.height,uv.width/tex.width,uv.height/tex.height));
            }
        }

        void DrawItem(ItemDef def, float y)
        {
            int count = inventory.GetItemCountPermanent(def);
            var row = new Rect(0,y,630,40);
            var color = colors[Group(def.tier)];
            Fill(row,row.Contains(Event.current.mousePosition) ? Raised : Row);
            Fill(new Rect(0,y,3,40),color);
            DrawIcon(def,new Rect(36,y+2,36,36));
            DrawEntry(def,y,count,color);
            bool available = CanAddItem(def);
            for (int i=0; i<steps.Length; i++)
            {
                bool allowed = i<3 ? count>0 : available && count<=int.MaxValue-steps[i];
                if (Button(new Rect(312+i*53,y+4,49,32),captions[i],false,allowed))
                    Change(def,steps[i]);
            }
        }

        Texture2D pointer;

        // RoR2 draws its software cursor beneath IMGUI. Use the same coordinates
        // as the buttons and draw the pointer last, outside the scroll clip.
        void DrawPointer(float scale)
        {
            if (Event.current.type != EventType.Repaint || !Application.isFocused || Cursor.visible) return;
            var pos = Event.current.mousePosition;
            if (!new Rect(0,0,680,510).Contains(pos)) return;
            if (!pointer)
            {
                string[] mask = {
                    "#", "##", "#w#", "#ww#", "#www#", "#wwww#", "#wwwww#",
                    "#wwwwww#", "#wwwwwww#", "#wwwwwwww#", "#wwwwwwwww#",
                    "#wwwwwwwwww#", "#wwwwww######", "#www#ww#",
                    "#ww# #ww#", "#w#  #ww#", "##    #ww#", "#     #ww#",
                    "       ##"
                };
                pointer = new Texture2D(13,mask.Length,TextureFormat.RGBA32,false);
                pointer.filterMode = FilterMode.Point;
                var pixels = new Color32[13*mask.Length];
                for (int y=0;y<mask.Length;y++)
                    for (int x=0;x<mask[y].Length;x++)
                        pixels[(mask.Length-1-y)*13+x] = mask[y][x]=='w' ? Color.white : Ink;
                pointer.SetPixels32(pixels);
                pointer.Apply(false,true);
            }
            float factor = Mathf.Max(1f,Screen.height/900f)/scale;
            GUI.DrawTexture(new Rect(pos.x,pos.y,13*factor,19*factor),pointer);
        }

        void OnGUI()
        {
            if (!cursor || CloseFromGui() || !Valid()) return;
            if (text == null)
            {
                text = new GUIStyle(GUIStyle.none) { clipping = TextClipping.Clip };
                field = new GUIStyle(GUI.skin.textField) { fontSize = 15, alignment = TextAnchor.MiddleLeft };
            }
            if (drag==0 && dragControl!=0)
            {
                if (GUIUtility.hotControl==dragControl) GUIUtility.hotControl=0;
                dragControl=0;
            }
            var matrix = GUI.matrix;
            float scale=WindowLayout();
            GUI.matrix=Matrix4x4.TRS(new Vector3(position.x,position.y,0),Quaternion.identity,new Vector3(scale,scale,1));
            try { DrawPanel(); DrawPointer(scale); }
            finally { GUI.matrix = matrix; }
        }

        void DrawPanel()
        {
            if (choosingPlayer) { DrawPlayers(); return; }
            if (multiplayer && (pending!=null || editing || (confirm!=null && !deleting)))
            {
                Fill(new Rect(108,98,464,40),Ink);
                Label(new Rect(120,100,440,36),"目标玩家    "+PlayerLabel(selected),16,Gold);
            }
            if (draft!=null || confirm!=null) { PresetUI(); return; }
            if (pending!=null) { DrawClear(); return; }
            if (editing) { DrawTarget(); return; }
            hovered=null;
            Color bg = Ink;
            bg.a = opacity.Value/100f;
            Fill(new Rect(0,0,680,510),bg);
            Fill(new Rect(0,0,680,2),Mint);
            Fill(new Rect(660,504,16,2),Mint);
            Fill(new Rect(674,490,2,16),Mint);
            Label(new Rect(16,8,130,34),"物品编辑器",21,Color.white);
            if (multiplayer)
            {
                Label(new Rect(148,8,102,34),"房主 · 联机",14,Gold);
                if (Button(new Rect(252,9,298,32),"切换玩家   "+PlayerLabel(selected),true))
                {
                    OpenRoster();
                    return;
                }
            }
            else
            {
                bool paused = Time.timeScale == 0f;
                Label(new Rect(148,8,145,34),paused ? "已暂停" : "游戏进行中",14,paused ? Mint : Gold);
                if (Button(new Rect(418,9,132,32),pause.Value ? "自动暂停  开" : "自动暂停  关",pause.Value))
                {
                    pause.Value = !pause.Value;
                    ApplyPause();
                }
            }
            if (Button(new Rect(558,9,106,32),"关闭  "+shortcut.Value)) { Close(); return; }
            Label(new Rect(16,49,44,32),"搜索",15,Muted);
            bool gear=page==3;
            bool library=page==4;
            string previous=library?presetQuery:gear?gearQuery:query;
            string next=GUI.TextField(new Rect(60,49,gear||library?604:468,32),previous,64,field);
            if (!gear && !library && Button(new Rect(536,49,128,32),owned ? "仅已拥有  开" : "仅已拥有  关",owned))
            {
                owned = !owned;
                scroll = Vector2.zero;
            }
            if (previous != next) scroll = Vector2.zero;
            if (library) presetQuery=next;
            else if (gear) gearQuery=next;
            else
                query = next;
            DrawLibraryBar();
            if (page==3) { DrawEquipment(); return; }
            if (page==4) { PresetUI(); return; }
            for (int i=0;i<tabs.Length;i++)
            {
                var r = new Rect(16+i*81,124,78,32);
                if (tab==i || r.Contains(Event.current.mousePosition)) Fill(r,Raised);
                if (tab==i) Fill(new Rect(r.x,154,78,2),colors[i]);
                Label(r,tabs[i],15,colors[i],TextAnchor.MiddleCenter);
                if (GUI.Button(r,GUIContent.none,GUIStyle.none) && tab!=i)
                {
                    tab=i;
                    lastTab.Value=i;
                    scroll=Vector2.zero;
                }
            }
            matches.Clear();
            foreach (var def in items)
            {
                if (!def || (page==1 && !favorites.Contains(def.name)) ||
                    (page==2 && !recent.Contains(def.name)) || (tab!=0 && Group(def.tier)!=tab) ||
                    (owned && inventory.GetItemCountPermanent(def)==0)) continue;
                if (Matches(def.nameToken,def.name,query)) matches.Add(def);
            }
            if (page==2 || order!=0) matches.Sort(CompareVisible);
            WheelEdit();
            scroll=GUI.BeginScrollView(new Rect(16,164,650,308),scroll,new Rect(0,0,630,matches.Count*44));
            try
            {
                int first=Mathf.Max(0,(int)(scroll.y/44));
                for (int i=first;i<Math.Min(matches.Count,first+9);i++) DrawItem(matches[i],i*44);
            }
            finally { GUI.EndScrollView(); }
            if (matches.Count==0) Label(new Rect(16,260,648,48),"没有匹配的物品",16,Muted,TextAnchor.MiddleCenter);
            Label(new Rect(16,479,180,30),"永久层数   /   "+matches.Count+" 项",14,Muted);
            Label(new Rect(198,479,466,30),message,14,Mint,TextAnchor.MiddleRight);
            if (new Rect(16,164,630,308).Contains(Event.current.mousePosition)) DrawTip();
        }
    }
}
