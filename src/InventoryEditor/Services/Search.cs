using System;
using System.Collections.Generic;
using RoR2;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        readonly Dictionary<string,string> searchKeys=new Dictionary<string,string>();

        bool Matches(string token,string id,string filter)
        {
            if (filter.Length==0 || id.IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0) return true;
            if (string.IsNullOrEmpty(token)) return false;
            if (!searchKeys.TryGetValue(token,out var key))
            {
                var local=Language.GetString(token) ?? token;
                var zh=Language.currentLanguageName=="zh-CN" ? local : Language.GetString(token,"zh-CN");
                if (string.IsNullOrEmpty(zh) || zh==token) zh=local;
                key=local+"|"+zh+"|"+Pinyin.Romanize(zh);
                searchKeys[token]=key;
            }
            return key.IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0;
        }
    }
}
