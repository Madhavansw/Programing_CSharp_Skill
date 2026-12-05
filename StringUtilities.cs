using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{
   

    public static class StringUtilities
    {
        public static string MakeReverseWithoutSpacesAndCommas(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;
            var _result = new StringBuilder(input.Length);
              for(int _length = input.Length -1;_length >= 0; _length--)
            {
                  char _c = input[_length];
                //if (_c != ' ' && _c != ',')
                //{
                //    _result.Append(input[_length]);
                //}
                if (char.IsLetterOrDigit(_c))
                    _result.Append(_c);
            }

              return _result.ToString();



        }
        public static string ReverseWithoutSpacesAndCommas(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var result = new StringBuilder(input.Length);

            for (int i = input.Length - 1; i >= 0; i--)
            {
                char c = input[i];

                if (c != ' ' && c != ',')
                    result.Append(c);
            }

            return result.ToString();
        }
    }
}
