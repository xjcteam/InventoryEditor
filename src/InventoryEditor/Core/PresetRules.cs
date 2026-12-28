using System;
using System.Collections.Generic;
using System.IO;

namespace InventoryEditor
{
    internal static class PresetRules
    {
        [Serializable]
        internal sealed class StackEntry
        {
            public string id;
            public int count;
        }

        [Serializable]
        internal sealed class Preset
        {
            public int version;
            public string name;
            public string equipment;
            public List<StackEntry> items;
            [NonSerialized] public string path;
        }

        internal static void Validate(Preset p)
        {
            if (p==null || p.version!=1 || string.IsNullOrWhiteSpace(p.name) || p.name.Length>40 ||
                p.items==null || p.items.Count>4096 || (p.equipment?.Length ?? 0)>256)
                throw new InvalidDataException("预设格式或名称无效");
            var keys=new HashSet<string>();
            foreach (var entry in p.items)
                if (entry==null || string.IsNullOrWhiteSpace(entry.id) || entry.id.Length>256 ||
                    entry.count<=0 || !keys.Add(entry.id))
                    throw new InvalidDataException("预设物品重复或数量无效");
            if (p.items.Count==0 && string.IsNullOrEmpty(p.equipment))
                throw new InvalidDataException("请先添加物品或装备");
        }

        internal static int Desired(int current,int requested,int mode)
        {
            if (mode==1) return checked(current+requested);
            return mode==2 ? Math.Max(current,requested) : requested;
        }

    }
}
