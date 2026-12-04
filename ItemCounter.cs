using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{

    public static class ItemCounter
    {
        // Array/list -> Dictionary: item -> count

        /*
         we are trying to convert Array/Liat  to dictionay!
         */
        public static Dictionary<string, int> CountOccurrences(
            IEnumerable<string> items,
            IEqualityComparer<string> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            comparer = comparer ?? StringComparer.Ordinal;

            var _res = items
                .Where(x => x != null)
                .GroupBy(x => x, comparer)
                .ToDictionary(g => g.Key, g => g.Count(), comparer);
            return _res;
        }

        // Array/list -> Dictionary: count -> list of items with that count
        public static Dictionary<int, List<string>> GroupItemsByCount(
            IEnumerable<string> items,
            IEqualityComparer<string> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            var _res = CountOccurrences(items, comparer)
                .GroupBy(kvp => kvp.Value, kvp => kvp.Key)
                .ToDictionary(g => g.Key, g => g.ToList());
            return _res;
        }

        // Dictionary -> Array, sorted by count (highest first), then by item name

        /*

         we  are trying to conver dictionay to Array 
        */
        public static KeyValuePair<string, int>[] ToSortedArray(
            Dictionary<string, int> counts)
        {
            if (counts == null)
                throw new ArgumentNullException(nameof(counts));

            var _res =  counts
                .OrderByDescending(kvp => kvp.Value)
                .ThenBy(kvp => kvp.Key, StringComparer.Ordinal)
                .ToArray();
            return _res;    
        }
    }
}
