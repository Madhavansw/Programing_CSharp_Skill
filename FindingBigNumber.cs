using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{
    internal static class FindingBigNumber
    {
        public static (int min,int max)FindBigNumber(this int[] numbers)
        {

            if (numbers == null || numbers.Length == 0)
            {
                throw new ArgumentException("Array must not be null or empty.", nameof(numbers));
            }
            int _min = int.MinValue;
            int _max = int.MaxValue;
            foreach(var _val in numbers)
            {
                if (_val > _min)
                    _min = _val;
                if (_val < _max)
                    _max = _val;        
            }
            return (_min, _max);
        }
    }
}
