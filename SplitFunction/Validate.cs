using System;
using System.Text.RegularExpressions;
using static System.Console;

namespace SplitFunction
{
    public class Validate
    {
        public Validate()
        {
            WriteLine("Please enter your name");
            string name = Console.ReadLine();

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name))
                {
                    WriteLine("The field for username cannot be empty!");
                    name = Console.ReadLine();
                    continue;

                }

                if (name.Length < 2)
                {
                    WriteLine("Name should be more than two characters long!!");
                    name = Console.ReadLine();
                    continue;

                }

                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                {
                    WriteLine("Name should only be alphabets no numbers");
                    name = Console.ReadLine();
                    continue;

                }



                break;
            }
        }
    }
}