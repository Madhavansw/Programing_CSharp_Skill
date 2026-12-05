using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{
    public static class StringExtension
    {
        private static readonly  char[] _separator = new []{ ' ', ',', '.', ';', ':', '!', '?', '\t', '\n', '\r' };

        public static string[] GetWordsInReverseOrder(this string sentence)
        {
           var _res = string.
                IsNullOrEmpty(sentence) ? Array.Empty<string>() : 
                sentence
                .Split(_separator, StringSplitOptions.RemoveEmptyEntries)
                .Reverse()
                .ToArray();

            return _res;


        }
    }
}
