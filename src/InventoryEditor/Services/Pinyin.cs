using System;
using System.IO;
using System.Text;
using System.Collections.Generic;


namespace InventoryEditor
{
    internal static class Pinyin
    {
        static readonly Dictionary<char,string> syllables=ReadPinyin();


        static Dictionary<char,string> ReadPinyin()
        {
            var map=new Dictionary<char,string>();
            using (var reader=new StreamReader(typeof(Pinyin).Assembly.GetManifestResourceStream("Pinyin.txt")))
            {
                string line;
                while ((line=reader.ReadLine())!=null)
                {
                    int space=line.IndexOf(' ');
                    if (space<1) continue;
                    var py=line.Substring(0,space);
                    for (int i=space+1;i<line.Length;i++) map[line[i]]=py;
                }
            }
            return map;
        }

        internal static string Romanize(string name)
        {
            var full=new StringBuilder();
            var initials=new StringBuilder();
            foreach (char c in name)
            {
                if (syllables.TryGetValue(c,out var py))
                {
                    full.Append(py);
                    initials.Append(py[0]);
                }
                else if (char.IsLetterOrDigit(c)) { full.Append(c); initials.Append(c); }
            }
            return full.ToString()+"|"+initials;
        }
    }
}
