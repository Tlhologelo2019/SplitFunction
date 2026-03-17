using System;
using static System.Console;

namespace SplitFunction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Validate UserInput = new Validate();
            string[] keywords = { "software", "web", "array", "oop", "debugging" };

            string[] reponce = {"Software development is the process of designing, building, testing, and maintaining software applications.",
                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
                "An array is a data structure that stores multiple values of the same type in a single variable.",
                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
                "Debugging is the process of identifying and fixing errors or bugs in a program."};

            while (true)
            {
                WriteLine("Ask any question related to software Development");
                Write("User: ");
                string questions = ReadLine().ToLower();

                if (questions == "exit")
                {
                    WriteLine("Good bye");
                    break;
                }

                string[] splitted = questions.Split(' ');

                bool found = false;

                foreach (string s in splitted)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s == keywords[i])
                        {
                            WriteLine($"Chatbot: {reponce[i]}");
                        }
                    }
                }

                    if (!found)
                    {
                        WriteLine("Rephrase or ask any software development related question");
                    }    
                
            }
        }
    }
}


//public class Program
//{
//    static void Main(string[] args)
//    {
//        string[] keywords = { "software", "web", "array", "oop", "debugging" };

//        string[] reponce = {"Software development is the process of designing, building, testing, and maintaining software applications.",
//                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
//                "An array is a data structure that stores multiple values of the same type in a single variable.",
//                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
//                "Debugging is the process of identifying and fixing errors or bugs in a program."};

//        while (true)
//        {
//            WriteLine("Ask questions that are related to Software development.");
//            Write("User: ");
//            string question = ReadLine().ToLower();

//            string[] separate = question.Split(' ');
//            bool found = false;

//            foreach (string s in separate)
//            {
//                for (int i = 0; i < keywords.Length; i++)
//                {
//                    if (s == keywords[i])
//                    {
//                        WriteLine("Here is your responce");
//                        WriteLine($"Chatbot: {reponce[i]}");
//                        found = true;
//                        break;
//                    }

//                }

//                if (found)
//                {
//                    break;
//                }
//            }
//            if (question == "exit")
//            {
//                Console.WriteLine("ChatBot: Goodbye! Keep coding.");
//                break;
//            }

//            if (!found)
//            {
//                Console.WriteLine("Chatbot: Sorry, I don't have information about that topic.");
//            }



//        }

//    }
//}

