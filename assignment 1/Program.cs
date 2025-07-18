using System.ComponentModel.Design;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;

namespace assignment_1
{
    internal class Program
    {
        class person
        {
            public string name;
        }
        static void Main(string[] args)
        {
            #region 01

            Console.WriteLine("enter your numder ");
            string number = Console.ReadLine();
            Console.WriteLine($"your number " + number);

            #region 02

            Console.Write("enter your number  ");
            string input = Console.ReadLine();

            string numOnly = "";
            foreach (char c in input)
            {
                if (c >= '0' && c <= '9')
                {
                    numOnly += c;
                }
            }
            if (numOnly.Length > 0)
            {
                int num = int.Parse(numOnly);
                Console.WriteLine("convert num " + number);
            }
            else
            {
                Console.WriteLine("not avelable");
            }

            #region 03

            Console.WriteLine("enter your number ");
            float num1 = float.Parse(Console.ReadLine());
            Console.WriteLine("enmter your number ");
            float num2 = float.Parse(Console.ReadLine());
            float result = num1 + num2;
            Console.WriteLine($"the result is " + result);

            #region 04

            Console.WriteLine("pls enter your sentence");
            string sentence = Console.ReadLine();
            Console.WriteLine("enter your start");
            int start = int.Parse(Console.ReadLine());
            Console.WriteLine("enter your end ");
            int end = int.Parse(Console.ReadLine());
            int Length = end - start;
            if (start >= 0 && end <= sentence.Length && Length > 0)
            {
                string result1 = sentence.Substring(start, Length);
                Console.WriteLine("sub sentence=====>  " + result1);
            }
            else { Console.WriteLine("invaled stert and end sentence"); }

            #region 05

            int a = 10;
            int b = 20;
            a = 30;
            Console.WriteLine("value of a = " + a);
            Console.WriteLine("value of b = " + b);

            #region 06

            person person1 = new person();

            Console.WriteLine("enter your name ");
            person1.name = Console.ReadLine();

            Console.WriteLine("enter your new name ");
            string person2= Console.ReadLine();

            person person02 = person1;

            Console.WriteLine("person1 name " + person1);

            Console.WriteLine("person2 name " + person02);

            #region 07

            Console.WriteLine("enter yor sentence");
           string  firstname = Console.ReadLine();

            Console.WriteLine("enter your second string");
            string secondname = Console.ReadLine();

             string names  = firstname +" "+ secondname;
            Console.WriteLine("result " + names);

            #region 08

            d = 1;
            couse toint32 return true;

            #region 09

            Print 6 1;

            #region 10 
            7 7




        }
    }
    }
