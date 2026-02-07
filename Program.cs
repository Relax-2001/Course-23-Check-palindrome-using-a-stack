using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Check_palindrome_using_a_stack
{
    internal class Program
    {
        public static bool IsPalindrome(string ToCheck)
        {
           Stack<char> chars = new Stack<char>(ToCheck);

            foreach(var c in ToCheck)
            {
                if (c != chars.Pop())
                {
                    return false;
                }
            }

            return true;
        }
        static void Main(string[] args)
        {
            string input = "madam";
            Console.WriteLine($"Is \"{input}\" a palindrome? {IsPalindrome(input)}");


            input = "hello";
            Console.WriteLine($"Is \"{input}\" a palindrome? {IsPalindrome(input)}");

            Console.ReadKey();
        }
    }
}
