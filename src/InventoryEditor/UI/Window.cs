using BepInEx.Configuration;
using UnityEngine;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        ConfigEntry<int> left,top,lastTab;
        ConfigEntry<bool> wheel;
        int drag,dragControl;
        Vector2 anchor,origin,position;
        float initialScale,liveScale;

        void InitWindow()
        {
            var fraction=new AcceptableValueRange<int>(0,10000);
            left=Config.Bind("Display","WindowX",5000,new ConfigDescription("窗口横向位置",fraction));
            top=Config.Bind("Display","WindowY",5000,new ConfigDescription("窗口纵向位置",fraction));
            lastTab=Config.Bind("Display","LastTier",0,new ConfigDescription("上次使用的物品分类",
                new AcceptableValueRange<int>(0,tabs.Length-1)));
            tab=lastTab.Value;
            wheel=Config.Bind("General","WheelEdit",true,"在数量上滚动鼠标滚轮调整层数");
        }

        static float Fit(int width,int height,float scale)
        {
            return Mathf.Min(scale,Mathf.Min(width/704f,height/534f));
        }

        static float Place(int length,float extent,int fraction)
        {
            return 8f+(length-extent-16f)*fraction/10000f;
        }

        void FinishDrag()
        {
            if (drag==0) return;
            if (drag!=1 && liveScale!=initialScale) size.Value=Mathf.RoundToInt(liveScale*100);
            left.Value=Mathf.RoundToInt(10000*(position.x-8)/Mathf.Max(1,Screen.width-680*liveScale-16));
            top.Value=Mathf.RoundToInt(10000*(position.y-8)/Mathf.Max(1,Screen.height-510*liveScale-16));
            drag=0;

        }

        // Handle screen coordinates before the IMGUI scale transform.
        float WindowLayout()
        {
            var e=Event.current;
            int control=GUIUtility.GetControlID(723411,FocusType.Passive);
            float limit=Fit(Screen.width,Screen.height,1.8f);
            if (drag==0)
            {
                liveScale=Mathf.Min(limit,size.Value/100f);
                position=new Vector2(Place(Screen.width,680*liveScale,left.Value),
                    Place(Screen.height,510*liveScale,top.Value));
                if (e.type==EventType.MouseDown && e.button==0 && !choosingPlayer && !editing && pending==null &&
                    draft==null && confirm==null && GUIUtility.hotControl==0)
                {
                    Vector2 p=(e.mousePosition-position)/liveScale;
                    if (new Rect(-5,-5,690,520).Contains(p))
                    {
                        int x=p.x<5 ? 2 : p.x>675 ? 4 : 0;
                        int y=p.y<5 ? 8 : p.y>505 ? 16 : 0;
                        drag=x|y;
                        if (drag==0 && p.x<(multiplayer?248:410) && p.y<44) drag=1;
                        if (drag!=0)
                        {
                            anchor=e.mousePosition;
                            origin=position;
                            initialScale=liveScale;
                            GUIUtility.hotControl=dragControl=control;
                            e.Use();
                        }
                    }
                }
            }
            else if (e.type==EventType.MouseUp || !Application.isFocused || GUIUtility.hotControl!=dragControl)
            {
                if (GUIUtility.hotControl==dragControl) GUIUtility.hotControl=0;
                FinishDrag();
                dragControl=0;
                if (e.type==EventType.MouseUp) e.Use();
            }
            else if (e.type==EventType.MouseDrag)
            {
                var delta=e.mousePosition-anchor;
                if (drag==1) position=origin+delta;
                else
                {
                    float dx=(drag&6)==0?0:delta.x/680f*((drag&2)!=0?-1:1);
                    float dy=(drag&24)==0?0:delta.y/510f*((drag&8)!=0?-1:1);
                    liveScale=Mathf.Clamp(initialScale+(Mathf.Abs(dx)>Mathf.Abs(dy)?dx:dy),
                        Mathf.Min(.7f,limit),limit);
                    position=origin;
                    if ((drag&2)!=0) position.x+=680*(initialScale-liveScale);
                    if ((drag&8)!=0) position.y+=510*(initialScale-liveScale);
                }
                position.x=Mathf.Clamp(position.x,8,Screen.width-680*liveScale-8);
                position.y=Mathf.Clamp(position.y,8,Screen.height-510*liveScale-8);
                e.Use();
            }
            return liveScale;
        }

        void WheelEdit()
        {
            var e=Event.current;
            if (!wheel.Value || e.type!=EventType.ScrollWheel || e.delta.y==0 ||
                !new Rect(250,164,74,308).Contains(e.mousePosition)) return;
            float y=e.mousePosition.y-164+scroll.y;
            int row=(int)(y/44);
            if (row<0 || row>=matches.Count || y%44<4 || y%44>=36) return;
            Change(matches[row],e.delta.y<0?1:-1);
            e.Use();
        }
    }
}
