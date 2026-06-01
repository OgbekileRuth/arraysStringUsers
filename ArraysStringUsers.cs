using System;

namespace ArraysStringUser
{
    internal class ArraysStringUsers
    {
        public static string ConcatenateStrings(string first, string second)
    {
            return first + second;    
    }
    public static string ConcatenateStrings_two(string first, string second)
        {
            return first + second;
        }
        public static void SubstringOperation()
        {
            string f = "ScreenRecord";
            int startIndex = 6;
            int length = 6;
            Console.WriteLine(f.Substring(startIndex,length));
           
            string s = "Bluetooth";
            int startIndex2 = 0;
            int length2 = 4;
            Console.WriteLine(s.Substring(startIndex2, length2));
        }
        
    }
}

