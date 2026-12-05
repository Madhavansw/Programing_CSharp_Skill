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

        public static string[] GetWordsInReverseOrderWithOutLinq(this string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence))
            {
                return Array.Empty<string>();
            }

            var words = new List<string>();
            int end = -1; // last index of the current word, or -1 if not in a word

            // Go to -1 so the first word in the sentence is added too.
            for (int i = sentence.Length - 1; i >= -1; i--)
            {
                bool isSeparator = i < 0 || Array.IndexOf(_separator, sentence[i]) >= 0;

                if (!isSeparator)
                {
                    if (end < 0) end = i;
                }
                else if (end >= 0)
                {
                    words.Add(sentence.Substring(i + 1, end - i));
                    end = -1;
                }
            }

            return words.ToArray();
        }
    }
}
