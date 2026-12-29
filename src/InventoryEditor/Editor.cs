using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace InventoryEditor
{
    [BepInDependency("com.rune580.riskofoptions",BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("xjcteam.inventoryeditor", "InventoryEditor", "1.0.1")]
    public sealed partial class Editor : BaseUnityPlugin
    {
        readonly List<ItemDef> items = new List<ItemDef>();
        RoR2.UI.MPEventSystem cursor;
        Inventory inventory;
        Run run;
        Stage stage;
        Vector2 scroll;
        string query = "", message = "";
        bool owned;
        ConfigEntry<bool> pause;
        ConfigEntry<KeyboardShortcut> shortcut;
        ConfigEntry<int> opacity, size;
        PauseStopController ownedPause;
        bool pauseConfirmed;

        void Awake()
        {
            InitLibrary();
            pause = Config.Bind("General", "PauseOnOpen", true, "打开物品编辑器时暂停单人游戏");
            shortcut = Config.Bind("General", "ToggleKey", new KeyboardShortcut(KeyCode.F8), "打开或关闭编辑器的按键");
            opacity = Config.Bind("Display", "Opacity", 74,
                new ConfigDescription("背景不透明度 (%)", new AcceptableValueRange<int>(25, 100)));
            size = Config.Bind("Display", "Scale", 100,
                new ConfigDescription("窗口缩放 (%)", new AcceptableValueRange<int>(70, 180)));
            InitWindow();
            Language.onCurrentLanguageChanged+=LanguageChanged;
#if RISK_OF_OPTIONS
            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.rune580.riskofoptions"))
            {
                try { RegisterOptions(); }
                catch (Exception ex) { Logger.LogWarning(ex); }
            }
#endif
        }

        void ApplyPause()
        {
            if (multiplayer || !RoR2Application.isInSinglePlayer) return;
            if (!pause.Value) { ReleasePause(); return; }
            var controller = PauseStopController.instance;
            if (!controller || !controller.canControlPause || controller.NetworkisPaused ||
                PauseManager.PauseScreenIsOpen() || Time.timeScale == 0f || ownedPause) return;
            ownedPause = controller;
            controller.Pause(true);
        }

        void ReleasePause()
        {
            var previous = ownedPause;
            ownedPause = null;
            pauseConfirmed = false;
            if (!RoR2Application.isInSinglePlayer || !NetworkServer.active || !previous || previous != PauseStopController.instance || !NetworkManager.singleton ||
                !NetworkManager.singleton.isNetworkActive || !NetworkClient.active) return;
            var screen = FindObjectOfType<RoR2.UI.PauseScreenController>();
            if (!screen || screen.isMinimallyPause) previous.Pause(false);
        }

        void LanguageChanged()
        {
            searchKeys.Clear();
            lastTip=null;
        }

        void OnDestroy()
        {
            Language.onCurrentLanguageChanged-=LanguageChanged;
            if (pointer) Destroy(pointer);
            ReleaseIcons();
        }
        void OnDisable() => Close();

        void Close()
        {
            FinishDrag();
            ReleasePause();
            if (cursor) cursor.cursorOpenerCount--;
            choosingPlayer=false;
            roster.Clear();
            host=selected=null;
            multiplayer=false;
            cursor = null;
            inventory = null;
            run = null;
            stage=null;
            lastTip=null;
            searchKeys.Clear();
            pending = null;
            draft=confirm=null;
            draftDefs.Clear();
            editing = null;
            items.Clear();
            matches.Clear();
        }

        readonly ToggleKeyGate toggleKey = new ToggleKeyGate();

        bool RequiredKeysHeld()
        {
            foreach (var modifier in shortcut.Value.Modifiers)
                if (!Input.GetKey(modifier)) return false;
            return true;
        }

        bool CloseFromGui()
        {
            var e = Event.current;
            var key = shortcut.Value.MainKey;
            if (key == KeyCode.None || e.keyCode != key) return false;
            if (e.type == EventType.KeyUp) toggleKey.Release();
            if (e.type != EventType.KeyDown) return false;
            bool close = toggleKey.Press(Time.frameCount, false, RequiredKeysHeld());
            if (!close) return false;
            e.Use();
            Logger.LogDebug("InventoryEditor: closing editor via IMGUI shortcut");
            Close();
            return true;
        }

        void Update()
        {
            var key = shortcut.Value.MainKey;
            if (key != KeyCode.None && Input.GetKeyUp(key)) toggleKey.Release();
            bool toggle = key != KeyCode.None && Input.GetKeyDown(key) &&
                toggleKey.Press(Time.frameCount, true, RequiredKeysHeld());
            bool open = !ReferenceEquals(cursor, null);
            if (open && toggle)
            {
                Logger.LogDebug("InventoryEditor: closing editor via Update shortcut");
                Close();
                return;
            }
            PruneHistory();
            if (open)
            {
                if (ownedPause)
                {
                    if (ownedPause.NetworkisPaused) pauseConfirmed = true;
                    else if (pauseConfirmed) ownedPause = null;
                }
                if (!stage || stage!=Stage.instance || !cursor || !inventory || run != Run.instance || Current() != inventory) Close();
                return;
            }
            if (!toggle || !Stage.instance || !HasAccess()) return;
            multiplayer=!RoR2Application.isInSinglePlayer;
            host=selected=multiplayer ? LocalUserManager.readOnlyLocalUsersList[0].currentNetworkUser : null;
            inventory = Current();
            if (!inventory) return;
            cursor = LocalUserManager.readOnlyLocalUsersList[0].eventSystem;
            if (!cursor) return;
            cursor.cursorOpenerCount++;
            run = Run.instance;
            stage=Stage.instance;
            Logger.LogDebug("InventoryEditor: opening editor via shortcut");
            SelectPlayer(selected,inventory);
            ApplyPause();
            if (page==4) ReloadPresets();
        }

        static int CompareItems(ItemDef a, ItemDef b)
        {
            int group = Group(a.tier).CompareTo(Group(b.tier));
            return group != 0 ? group : ((int)a.itemIndex).CompareTo((int)b.itemIndex);
        }

        void Change(ItemDef def, int delta)
        {
            if (!Valid()) return;
            int before = inventory.GetItemCountPermanent(def);
            if (delta > 0 && CanAddItem(def) && before <= int.MaxValue - delta)
                inventory.GiveItemPermanent(def, delta);
            else if (delta < 0 && before > 0)
                inventory.RemoveItemPermanent(def, Math.Min(before, -delta));
            int after = inventory.GetItemCountPermanent(def);
            if (after != before)
            {
                SaveEdit(new Dictionary<ItemDef,int> { {def,before} });
                Record(def.name);
            }
            message = Language.GetString(def.nameToken) + "   " + before + " → " + after;
        }

    }
}
