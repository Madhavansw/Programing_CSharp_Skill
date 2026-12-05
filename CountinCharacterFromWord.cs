using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{
    internal static class CountingCharacterFromWord
    {

        public static Dictionary<char,int> CountCharacters( this string input)
        {
            var _dic = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (char.IsLetterOrDigit(c)) // Count only letters and digits
                {
                    _dic.TryGetValue(c, out int count);
                    _dic[c] = count + 1;
                }
            }
            return _dic;
        }
    }
}
