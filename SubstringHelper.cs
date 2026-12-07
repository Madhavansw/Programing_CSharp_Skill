

namespace ConsoleApp1
{
    using Programing_CSharp_Skill;
    using System;
    using System.Collections.Generic;
    using System.Linq;




   

    internal static class SubstringHelper
    {

        public static IEnumerable<string> OwnFindAllSubstrings(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                yield break;
            }
            

        }
        /// <summary>
        /// Returns all substrings. Returns nothing for null or empty input.
        /// </summary>
        public static IEnumerable<string> FindAllSubstrings(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                yield break;
            }

            for (int start = 0; start < str.Length; start++)
            {
                for (int length = 1; length <= str.Length - start; length++)
                {
                    yield return str.Substring(start, length);
                }
            }
        }
    }
}
