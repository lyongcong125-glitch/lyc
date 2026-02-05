using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManageSystem
{
    internal class GlobalData
    {
        public static Dictionary<string, object> gdata = new Dictionary<string, object>();
        public static void AddData(string key, object value)
        {
            gdata.Add(key, value);
        }

        public static object GetData(string key)
        {
            if (gdata.ContainsKey(key))
            {
                object value = gdata[key];
                return value;
            }

            return null;
        }
        //18696572966

        public static void RemoveData(string key)
        {
            if (gdata.ContainsKey(key)) { gdata.Remove(key); }
        }
    }
}
