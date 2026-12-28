using System.Collections.Generic;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        bool multiplayer, choosingPlayer;
        NetworkUser host, selected;
        readonly List<NetworkUser> roster = new List<NetworkUser>();
        Vector2 playerScroll;

        static bool HasAccess()
        {
            if (!NetworkServer.active) return false;
            var locals = LocalUserManager.readOnlyLocalUsersList;
            var local = locals.Count == 1 ? locals[0].currentNetworkUser : null;
            return HostRules.CanOpen(NetworkServer.active, RoR2Application.isInSinglePlayer,
                NetworkServer.localClientActive, locals.Count, local && local.isServer && local.isLocalPlayer);
        }

        static Inventory PlayerBag(NetworkUser user)
        {
            if (!user || !user.master || !user.masterController) return null;
            var controller = user.masterController;
            if (!HostRules.CanTarget(RoR2Application.isInSinglePlayer,
                NetworkUser.readOnlyInstancesList.Contains(user), user.isParticipating,
                controller.isConnected && controller.networkUser == user, user.isServer)) return null;
            return user.master.inventory;
        }

        Inventory Current()
        {
            if (!Run.instance || !HasAccess()) return null;
            bool singlePlayer = RoR2Application.isInSinglePlayer;
            if (multiplayer != !singlePlayer) return null;
            var local = LocalUserManager.readOnlyLocalUsersList[0];
            if (multiplayer)
            {
                if (!host || host != local.currentNetworkUser || !host.isServer) return null;
                return PlayerBag(selected);
            }
            return local.cachedMaster ? local.cachedMaster.inventory : null;
        }

        bool CanAddItem(ItemDef def)
        {
            if (!def || !run) return false;
            bool dio = def == RoR2Content.Items.ExtraLife;
            return HostRules.CanAddItem(run.IsItemAvailable(def.itemIndex),
                dio && multiplayer && HasAccess(), dio, def.hidden, def.isConsumed,
                dio && run.IsItemExpansionLocked(def.itemIndex));
        }

        void SelectPlayer(NetworkUser user, Inventory bag)
        {
            selected = user;
            inventory = bag;
            choosingPlayer = false;
            roster.Clear();
            message = "";
            scroll = Vector2.zero;
            items.Clear();
            matches.Clear();
            for (int i = 0; i < ItemCatalog.itemCount; i++)
            {
                var def = ItemCatalog.GetItemDef((ItemIndex)i);
                if (def && !def.hidden && (CanAddItem(def) ||
                    inventory.GetItemCountPermanent(def) > 0)) items.Add(def);
            }
            items.Sort(CompareItems);
        }

        string PlayerLabel(NetworkUser user)
        {
            if (!user) return "已离开";
            string name = (user.userName ?? "").Replace('<','＜').Replace('>','＞').Replace('\n',' ').Replace('\r',' ');
            return (user == host ? "自己  " : "") + "#" + user.netId + "  " + name;
        }

        void OpenRoster()
        {
            roster.Clear();
            foreach (var user in NetworkUser.readOnlyInstancesList)
                if (PlayerBag(user)) roster.Add(user);
            choosingPlayer = true;
            playerScroll = Vector2.zero;
        }

        void DrawPlayers()
        {
            Fill(new Rect(100,66,480,378),Ink);
            Label(new Rect(120,76,300,36),"选择本局玩家",19,Mint);
            if (Button(new Rect(464,78,96,32),"返回")) { choosingPlayer=false; return; }
            playerScroll = GUI.BeginScrollView(new Rect(120,122,440,302),playerScroll,
                new Rect(0,0,418,roster.Count*50));
            try
            {
                for (int i=0;i<roster.Count;i++)
                {
                    var user=roster[i];
                    var bag=PlayerBag(user);
                    string label=bag ? PlayerLabel(user) : "已离开";
                    if (Button(new Rect(0,i*50,418,44),label,user==selected,bag) && bag && Valid())
                    {
                        SelectPlayer(user,bag);
                        break;
                    }
                }
            }
            finally { GUI.EndScrollView(); }
        }
    }
}
