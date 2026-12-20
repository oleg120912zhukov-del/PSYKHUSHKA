using System.Collections.Generic;

namespace Psykhushka {
    public static class Inventory {
        static readonly HashSet<string> ids = new HashSet<string>();
        public static bool Has(string id) => ids.Contains(id);
        public static bool Add(string id) => !string.IsNullOrWhiteSpace(id) && ids.Add(id);
        public static void Clear() => ids.Clear();
    }
}
