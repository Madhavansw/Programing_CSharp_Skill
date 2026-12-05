using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{
   public static  class SentenceToWord
    {

        //private static readonly char[] _separators = new char[] { ' ', ',', '.', ';', ':', '!', '?', '\t', '\n', '\r' };
        private static readonly char[] Separators =
        { ' ', ',', '.', ';', ':', '!', '?', '\t', '\n', '\r' };

        /// <summary>
        /// Splits a sentence into words and returns them in reverse order.
        /// Returns an empty array for null or blank input.
        /// </summary>
        public static string[] ConvertSentenceToWord(string sentence)
        {
            var _res =string.IsNullOrWhiteSpace(sentence)
                ? Array.Empty<string>()
                : sentence
                    .Split(Separators,
                    StringSplitOptions.RemoveEmptyEntries)
                    .Reverse()
                    .ToArray();
            return _res;

        }
            
    }
}
