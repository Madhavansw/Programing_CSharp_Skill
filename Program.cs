

namespace ConsoleApp1
{
    using Programing_CSharp_Skill;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml.Schema;

    public class Program
    {



        static void Main(string[] args)
        {
            //PrintRectangle();
            //PrintLeftTriangle(0);
            //PrintRightTriangle(5);
            //int?[] numbers = { 12, 5, null, 89, 3, 47 };

            //// call the method
            //var (min, max) = FindMinMax(numbers);
            //Console.WriteLine($"Min:{min}, Max:{max}");
            //PrintCenterTriangle(10);
            //PrintDiamond(10);
            //PrintNumberDesc(10);
            //PrintNumberAse(10);
            //    var data = new int?[] { 5, null, 2, 9, null, -1 };

            //   var _re =  SortDescending(data);
            //    _re.ToList().ForEach((x) =>
            //    {
            //        Console.WriteLine($"items: {x}");
            //    });

            //   var _res_desc = SortDescending(data, removeNulls: true); // 9, 5, 2, -1
            //   foreach(var item in _res_desc)
            //    {
            //        Console.WriteLine($"items: {item}");
            //    }

            //    Console.ReadLine();
            //var items = new[] { "Apple", "apple", "APPLE", "Banana" };

            //var normal = CountOccurrences(items);
            //// { "Apple": 1, "apple": 1, "APPLE": 1, "Banana": 1 }

            //var ignoreCase = CountOccurrences(items, StringComparer.OrdinalIgnoreCase);
            //// { "Apple": 3, "Banana": 1 }

            //string[] arr = { "Apple", "apple", "Banana", "Cherry", "Cherry", "Cherry", null };

            // Array -> Dictionary (case-insensitive)
            //var counts = ItemCounter.CountOccurrences(arr, StringComparer.OrdinalIgnoreCase);
            //foreach (var kvp in counts)
            //    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            // Apple: 2
            // Banana: 1
            // Cherry: 3

            // Count -> items
            //var byCount = ItemCounter.GroupItemsByCount(arr, StringComparer.OrdinalIgnoreCase);
            //foreach (var kvp in byCount)
            //    Console.WriteLine($"count {kvp.Key}: {string.Join(", ", kvp.Value)}");
            // count 2: Apple
            // count 1: Banana
            // count 3: Cherry

            // Dictionary -> sorted Array
            //var sorted = ItemCounter.ToSortedArray(counts);
            //foreach (var kvp in sorted)
            //    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            // Cherry: 3
            // Apple: 2
            // Banana: 1


            //Console.WriteLine(ignoreCase["apple"]); // 3, lookup also ignores case
            //var  obj1 = SingletonPattern.Instance;

            //var  obj2 = SingletonPattern.Instance;

            //var  obj3 = SingletonPattern.Instance;

            //obj1.ShowMessage();

            //Console.WriteLine(obj1 == obj2); // True
            //Console.WriteLine(obj2 == obj3); // True
            //var _res = StringUtilities.MakeReverseWithoutSpacesAndCommas("Hello, World! This is a test string.");
            //Console.WriteLine(_res); // Output: gnirtstsetasihtdlroWolleH
            //int[] numbers = { 25, 7, 98, -4, 56 };

            //var (min, max) = numbers.FindBigNumber();

            //Console.WriteLine($"Min: {min}");   // Min: -4
            //Console.WriteLine($"Max: {max}");   // Max: 98

            //Console.WriteLine(string.Join(" ", "abc".FindAllSubstrings()));
            //// a ab abc b bc c
            ///


            //    string input = "ABC";
            //var  _res = input.Substring(0,input.Length - 1);
            //var _res_sm = input.SelectMany((ch, index) =>
            //{
            //    return $"{ch}+{index}";
            //});
            //var _res_list = _res_sm.ToList();


            //    var result = GetPermutations(input);

            //    foreach (var item in result)
            //    {
            //        Console.WriteLine(item);
            //    }


            //string[] _str = new string[] { "Mango", "Apple", "Orange", "PineApple" };
            //string input = "I am a Dotnet Developer";
            //var words = input
            //    .Split(' ')
            //    .Select(x => x);

            //var result = input.Split(' ').Reverse() ;
            //var _res = string.Join(" ",result);

            //Console.WriteLine(result);
            //string str = "Hello, World! This is a test string.";
            //var _res = str
            //    .ToList();
            //var _res_arr = str
            //    .ToArray();
            //var _res_char_arr = str
            //    .ToCharArray();
            //var _sb = new StringBuilder();
            //_sb
            //    .Append(_res_arr)
            //    .ToString();


            //var ages = new Dictionary<string, int[]>();
            //var ages2 = new Dictionary<string, int[]>
            //            {
            //                { "Ravi", new int []{40 } },
            //                { "Priya", new int[]{30 } }
            //            };
            //var _dic_list = ages2.SelectMany(kp => kp.Value.Select(v => new KeyValuePair<string,int>(kp.Key,v)));

            //var ages3 = new Dictionary<string, List<int>>
            //        {
            //            { "Ravi", new List<int> { 20 } },
            //            { "Priya", new List<int> { 30 } }
            //        };

            //    var ages2 = new Dictionary<string, int[]>
            //{
            //    { "Ravi",  new int[] { 40 ,20,30} },
            //    { "Priya", new int[] { 30 } }
            //};


            //    var _res_list = str
            //        .Where(x => 
            //        !char.IsWhiteSpace(x))
            //        .ToList();
            //    var _res_arr = str
            //        .Where(x => !char.IsWhiteSpace(x))
            //        .ToArray();


            //    char[] _separator = new char[] { ' ', ',', '.', '!', '?' };

            //    var _res_dic = str
            //        .Where(c => !_separator.Contains(c))   // skip separators
            //        .GroupBy(c => c)
            //        .ToDictionary(g => g.Key, g => g.Count());


            //ReverseWords<string>(str);

            // Calling
            //int x = 10;
            //int y = 20;

            //SwapWithTemp(ref x, ref y);
            //Console.WriteLine($"after swapping x: {x} y:{y}");
            //int[] numbers = { 10, 20, 30, 40, 50 };

            //Console.WriteLine(string.Join(", ", numbers));

            //SwapArrayElements<int>(numbers, 0, 4);

            //Console.WriteLine(string.Join(", ", numbers));

            //string str = "Welcome to CSharp programing";
            //var _list = str
            //    .Where(x => x != ' ')
            //    .ToList();
            //var _list_str = string.Join("", _list);
            //var _str_con = new string(_list.ToArray());
            //var _str_con_func = string.Concat(_list);
            ///
            ///<summary
            ///This is dummy checking for   CICD pipe line!
            ///</summay>


            //Console.WriteLine(_list_str);

            //string str = "Welcome to CSharp programing";
            //var list = new List<string> { "Hello, world!", "Welcome" };
            //var arrayList = new ArrayList { "CSharp programing", 10, 20 };
            //var dict = new Dictionary<int, string> { { 1, "New Delhi" }, { 2, "Mumbai" } };
            //int[] array = { 10, 20, 30 };

            //ToWords(list, x => x);
            //ToWords(array, x => x);
            //ToWords(dict, x => x);
            //ToWords(arrayList, x => x);
            //Recursive(5);
            //var result =   PermutativeToNumber(5);
            //   Console.WriteLine(result);

            //PrintCountdown(0);
            //PrintCountUp(10);
            //       var result = FindOddNumber(7)
            //? "This is an odd number."
            //: "This is not an odd number.";

            //       Console.WriteLine(result);
            //var result = FindPrimeNumber(9) ? "This prime number" : "This isn't primeNumber";

            //Console.WriteLine(result);
            //PrintEvenNumberRange(100);
            PrintUpDown(100);


        Console.ReadLine();


        }
        public static int RecursiveMulti(int number)
        {
            if (number < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(number), "Number cannot be negative.");

            if (number == 0 || number == 1)
                return 1;

            return number * RecursiveMulti(number - 1);
        }
        public static void RecursiveMethod(int number)
        {
            if (number <= 0)
            {
                return;
            }

            Console.WriteLine($"Item: {number}");

            number -= 4;

            RecursiveMethod(number);
        }
        public static void GroupWordsAndCount(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return;

            var wordCount = new Dictionary<string, int>();
            char[] _char_sep = new[] {' ', ',', '!', '\n', '\r', '\t' };

            string[] words = str.Split(
                ' ');

            foreach (string word in words)
            {
                 if(string.IsNullOrWhiteSpace(word))
                    continue;
                if (wordCount.ContainsKey(word))
                {
                    wordCount[word]++;
                }
                else
                {
                    wordCount[word] = 1;
                }
            }

            foreach (var item in wordCount)
            {
                Console.WriteLine($"Word: {item.Key}, Count: {item.Value}");
            }
        }
        public static void GroupCharAndCount(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return;

            var charCount = new Dictionary<char, int>();

            foreach (char ch in str)
            {
                if (char.IsWhiteSpace(ch))
                    continue;

                if (charCount.ContainsKey(ch))
                {
                    charCount[ch]++;
                }
                else
                {
                    charCount[ch] = 1;
                }
            }

            foreach (var item in charCount)
            {
                Console.WriteLine($"Character: {item.Key}, Count: {item.Value}");
            }
        }
        public static void PrintStrTopToDown(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return;

            for (int i = str.Length - 1; i >= 0; i--)
            {
                if (!char.IsWhiteSpace(str[i]))
                {
                    Console.WriteLine($"Char: {str[i]}");
                }
            }
        }
        public static void PrintStr(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                Console.WriteLine("Invalid string.");
                return;
            }

            foreach (char ch in str)
            {
                if (!char.IsWhiteSpace(ch))
                {
                    Console.WriteLine($"Char: {ch}");
                }
            }
        }

        public static void PrintNumbersDown(int? number = null)
        {
            try
            {
                // Validate null
                if (!number.HasValue)
                {
                    throw new ArgumentNullException(nameof(number),
                        "Number shouldn't be null!");
                }

                // Validate zero or negative number
                if (number.Value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(number),
                        "Number should be greater than zero!");
                }

                // Print numbers in descending order
                for (int i = number.Value; i > 0; i -= 4)
                {
                    Console.WriteLine($"Item: {i}");
                }
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void PrintUpDown(int number)
        {
            Console.WriteLine($"This is Increment!");
            for (int i = 1; i < number; i += 2)
            {
                Console.WriteLine($"item: {i}");
            }
            Console.WriteLine("This is Decrement!");
            for(int i = number; i > 0;i -= 2)
            {
                Console.WriteLine($"Item: {i}");
            }
        }


        public static void PrintEvenNumberRange(int number)
        {

            for (int i = number; i > 0; i += 10)
            {
                Console.WriteLine($"Item:{i}");
            }
           

        }

        public static bool FindPrimeNumber(int? number = null)
        {
            try
            {
                // Validate null
                bool isNotNull = number.HasValue
                    ? true
                    : throw new ArgumentNullException(nameof(number), "Number cannot be null.");

                // Validate number greater than 1
                bool isValidNumber = number.Value > 1
                    ? true
                    : throw new ArgumentException("Number should be greater than 1.");

                // Check even number
                bool isNotEven = number.Value % 2 != 0
                    ? true
                    : number.Value == 2
                        ? true
                        : throw new ArgumentException("Even numbers other than 2 are not prime.");

                // Check prime number
                bool isPrime = true;

                for (int i = 3; i * i <= number.Value; i += 2)
                {
                    if (number.Value % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                return isPrime;
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Number valiadation id done!");
            }

            return false;
        }

        public static bool FindOddNumber(int? number = null)
        {
            try
            {
                // Check whether the number is null
                bool isNotNull = number.HasValue
                    ? true
                    : throw new ArgumentNullException(nameof(number), "Number should not be null.");

                // Check whether the number is zero
                bool isNotZero = number.Value != 0
                    ? true
                    : throw new ArgumentException("Number should not be zero.");

                // Check whether the number is odd
                bool isOddNumber = number.Value % 2 != 0;

                return isNotNull && isNotZero && isOddNumber;
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Odd number validation completed!");
            }

            return false;
        }
        public static bool FindEvenNumber(int? number = null)
        {
            try
            {
                // Validate null
                bool isNotNull = number.HasValue
                    ? true
                    : throw new ArgumentNullException(nameof(number), "Number cannot be null.");

                // Validate zero
                bool isNotZero = number.Value != 0
                    ? true
                    : throw new ArgumentException("Number should not be zero.");

                // Check even number
                bool isEven = number.Value % 2 == 0;

                return isNotNull && isNotZero && isEven;
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Even number validation completed.");
            }

            return false;
        }
        public static void PrintCountUp(int x)
        {
            try
            {
                
                if (x <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(x),x,"value should be greater than x");
                }
                for (int i = 1; i <= x; i++)
                {
                    Console.WriteLine($"item : {i}");
                }

            }
            catch(ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }





        public static void PrintCountdown(int x)
        {
            try
            {
                if (x <= 0)
                    throw new ArgumentOutOfRangeException("Value must be greater than 0.");

                for (int i = x; i > 0; i--)
                {
                    Console.WriteLine($"item: {i}");
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }


        public static int PermutativeToNumber(int n)
        {
            //if (n == 0 || n == 1)
            //    return 1;
            //return n * PermutativeToNumber(n -1);

            //int perm = 1;
            //for(int i = n; i >=1; i--)
            //{
            //    perm = perm * i;
            //}
            //return perm;
            var r = 1;

            return r = r * PermutativeToNumber(n - 1);
            
          

        }

       public static void Recursive(int n)
        {
             if(n == 0) 
              return;
            n--;
            Console.WriteLine($"Item: {n}");
            Recursive(n);
        }

    
        public static TResult[] ToWords<TInput, TResult>(TInput input, Func<string, TResult> convert)
        {
            var separators = new[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\r', '\n' };
            string text;

            switch (input)
            {
                case string s:
                    text = s;
                    break;

                case IDictionary d:
                    text = string.Join(" ", d.Values.Cast<object>());
                    break;

                case IEnumerable e:
                    text = string.Join(" ", e.Cast<object>());
                    break;

                default:
                    text = input?.ToString();
                    break;
            }

            return string.IsNullOrWhiteSpace(text)
                ? Array.Empty<TResult>()
                : text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                      .Select(convert)
                      .ToArray();
        }



        public static Dictionary<char, int> CountCharacters(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return new Dictionary<char, int>();
            }

            return str
                .Where(c => !char.IsWhiteSpace(c))
                .GroupBy( x => char.ToLowerInvariant(x))
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public static Queue<char> StringToQueue(string str)
    {
        if (string.IsNullOrEmpty(str))
                return new Queue<char>();

        var separators = new HashSet<char> { ' ', ',', '.', '!', '?' };

        return new Queue<char>(str.Where(c => !separators.Contains(c)));
    }

        public static void SwapWithTemp(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }


        public static void SwapArrElements(int[] array, int firstIndex, int secondIndex)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if (firstIndex < 0 || firstIndex >= array.Length)
                throw new ArgumentOutOfRangeException(nameof(firstIndex));

            if (secondIndex < 0 || secondIndex >= array.Length)
                throw new ArgumentOutOfRangeException(nameof(secondIndex));

            int temp = array[firstIndex];
            array[firstIndex] = array[secondIndex];
            array[secondIndex] = temp;
        }



        public static void SwapArrayElements<T>(T[] array, int index1, int index2)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if (index1 < 0 || index1 >= array.Length ||
                index2 < 0 || index2 >= array.Length)
                throw new ArgumentOutOfRangeException("Invalid array index.");

            T temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;
        }



        public static Stack<char> StringToStackWithLINQ(string str)
        {
            if (string.IsNullOrEmpty(str)) return new Stack<char>();

            var separators = new HashSet<char> { ' ', ',', '.', '!', '?' };

            return new Stack<char>(str.Where(c => !separators.Contains(c)));
        }
        public static Stack<char> StringToStack(string str)
        {
            var stack = new Stack<char>();
            if (string.IsNullOrEmpty(str)) return stack;

            var separators = new HashSet<char> { ' ', ',', '.', '!', '?' };

            foreach (char c in str)
            {
                if (!separators.Contains(c))
                    stack.Push(c);
            }

            return stack;
        }


        public static List<char> StringToList(string str)
        {
            char[] _separator = new char[] { ' ', ',', '.', '!', '?' };
           var _res_char_arr =  str
                .Where(x => !_separator.Contains(x))
                .ToList();
            return _res_char_arr;



        }
        public static List<char> StringToListWithOutLinQ(string str)
        {
            if (string.IsNullOrEmpty(str)) return new List<char>();

            var separators = new HashSet<char> { ' ', ',', '.', '!', '?' };

            var result = new List<char>(str.Length);   // preallocate capacity

            foreach (char c in str)
            {
                if (!separators.Contains(c))
                    result.Add(c);
            }

            return result;
        }

        public static char[] StringToArray(string str)
        {
            var _separator = new char[] { ',', ' ', '.', '?', '!' };
            var _res_char_arr = str
                .Where(x => !_separator.Contains(x))
                .ToArray();
            return _res_char_arr;
        }
        public static char[] StringToArrayWithOutLinQ(string str)
        {
            if (string.IsNullOrEmpty(str)) return new char[0];

            var separators = new HashSet<char> { ',', ' ', '.', '?', '!' };

            var buffer = new char[str.Length];   // never needs more than the input length
            int count = 0;

            foreach (char c in str)
            {
                if (!separators.Contains(c))
                    buffer[count++] = c;
            }

            // Trim the buffer to the actual number of characters kept
            var result = new char[count];
            Array.Copy(buffer, result, count);
            return result;
        }

        public static Dictionary<char,int> StringToDictionary(string str)
        {
            var _separator = new char[] { ' ', ',', '.', '?', '!' };
           var _res_dic = str.Where(x => !_separator.Contains(x))
                .GroupBy(x => x)
                .ToDictionary(x => x.Key, x => x.Count());
            return _res_dic;

        }

        public static Dictionary<char, int> StringToDictionaryWithOutLinQ(string str, bool ignoreCase = false)
        {
            var separators = new HashSet<char> { ' ', ',', '.', '?', '!' };

            var counts = new Dictionary<char, int>();
            if (string.IsNullOrEmpty(str)) return counts;

            foreach (char c in str)
            {
                if (separators.Contains(c)) continue;

                char key = ignoreCase ? char.ToLowerInvariant(c) : c;

                int current;
                if (counts.TryGetValue(key, out current))
                    counts[key] = current + 1;   // key exists: increase it
                else
                    counts[key] = 1;             // key is new: start at 1
            }

            return counts;
        }


        private static void ReverseWords<T>(T source)
        {
            string str = "Hello, World! This is a test string.";
            char[] _separator = new char[] { ' ', ',', '.', '!', '?' };
            var _res = str.Split(_separator, StringSplitOptions.RemoveEmptyEntries)
               .Select(word => new string(word.Reverse().ToArray()));

            var _rev_str = string.Join(" ", _res);
            Console.WriteLine(_rev_str); // Output: olleH dlroW sihT si a tset gnirts
        }

        public static void PrintRectangle(int? rows = 5, int? column = null)
        {
            int height = rows ?? 3;     // if rows is null, use 3
            int width = column ?? 5;    // if column is null, use 5

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        public static void PrintLeftTriangle(int? row = 5)
        {
            int? height = row ?? 5;
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(row), "row value shuld be greater than zero!");
            }

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        public static void PrintRightTriangle(int? rows = null)
        {
            int height = rows ?? 5;     // null or omitted becomes 5

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rows), "Rows must be greater than zero.");
            }

            for (int i = 1; i <= height; i++)               // outer loop: rows
            {
                for (int j = 1; j <= height - i; j++)       // inner loop 1: spaces
                {
                    Console.Write(" ");
                }

                for (int k = 1; k <= i; k++)                // inner loop 2: stars
                {
                    Console.Write("*");
                }

                Console.WriteLine();                        // next line
            }
        }

        public static void PrintElementFromArr(int?[] arr)
        {
            if (arr == null)
            {
                Console.WriteLine("Array is null.");
                return;
            }

            // Print each array element
            foreach (var item in arr)
            {
                Console.WriteLine(item?.ToString() ?? "null");
            }
        }


        public static (int? Min, int? Max) FindMinMax(int?[] arr)
        {
            if (arr == null)
            {
                throw new ArgumentNullException(nameof(arr));
            }

            int? min = null;
            int? max = null;

            foreach (var item in arr)
            {
                // Skip null values
                if (item == null)
                    continue;

                // Initialize min and max with the first non-null value
                if (min == null || item < min)
                {
                    min = item;
                }

                if (max == null || item > max)
                {
                    max = item;
                }
            }

            return (min, max);
        }




        public static void PrintCenterTriangle(int? row)
        {
            if (row == null || row <= 0)
                return;

            for (int i = 1; i <= row; i++)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Print stars in between
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }


        public static void PrintDiamond(int? row)
        {


            // Upper half of diamond
            for (int i = 1; i <= row; i++)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Stars
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }

            // Lower half of diamond
            for (int i = row.Value - 1; i >= 1; i--)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Stars
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }
        public static void PrintNumberDesc(int? number)
        {
            for (int? i = number; i >= 0; i--)
            {
                Console.Write(" ");
                Console.Write(i);
            }
            Console.WriteLine();
        }


        public static void PrintNumberAse(int? number)
        {
            for (int? i = 0; i <= number; i++)
            {
                Console.Write(i);
                Console.Write(" ");
            }
            Console.WriteLine();
        }


        /// <summary>
        /// Returns a new array sorted in descending order. The input is not modified.
        /// </summary>
        /// <param name="source">The array to sort.</param>
        /// <param name="removeNulls">
        /// true: null items are dropped. false (default): null items are treated as 0.
        /// </param>
        public static int[] SortDescending(int?[] source, bool removeNulls = false)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var values = new int[source.Length];
            int count = 0;

            foreach (var item in source)
            {
                if (item.HasValue)
                    values[count++] = item.Value;
                else if (!removeNulls)
                    values[count++] = 0;
            }

            // Sort only the filled part (matters when nulls were removed).
            Array.Sort(values, 0, count);
            Array.Reverse(values, 0, count);

            if (count != values.Length)
                Array.Resize(ref values, count);

            return values;
        }

        public static Dictionary<string, int> CountOccurrences(
      IEnumerable<string> items,
      IEqualityComparer<string> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            comparer = comparer ?? StringComparer.Ordinal;

            return items
                .Where(x => x != null)
                .GroupBy(x => x, comparer)
                .ToDictionary(g => g.Key, g => g.Count(), comparer);
        }

       public  static IEnumerable<string> GetPermutations(string str)
        {
            if (str.Length == 1)
                return new[] { str };

            return str.SelectMany((ch, index) =>
                GetPermutations(
                    str.Remove(index, 1)
                ).Select(permutation => ch + permutation)
            );
        }





    }
}
