using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vince_ConsoleApp
{
    public class Test
    {
        public static void Testing()
        {
            Console.WriteLine("Testing");
            var input = Console.ReadLine();

            input = input.Trim(); //remove the white spaces

            string[] test = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach(var c in test)
            {
                Console.WriteLine(c);
            }

        }

        // TODO for practice:

        // data types
        // string methods
        // loops
        // control flows
        // array methods
        // object methods
        // math methods
        // date methods
        // number methods
        // promise methods
        // event methods
        // error handling


        public static void Learning()
        {
            // variables types
            //string name = "vince";
            //int age = 25;
            //float height = 5.9f;
            //double weight = 160.5;
            //char gender = 'm';
            //bool isworking = true;
            //Console.WriteLine($"my name is {name} and i am {age} years old.");
            //Console.WriteLine(height + " " + weight);
            //Console.WriteLine(gender);
            //Console.WriteLine(isworking);

            //bool isLoggedIn = true;

            //if (isLoggedIn)
            //{
            //    Console.WriteLine("Welcome back!");
            //}
            //else
            //{
            //    Console.WriteLine("Please log in.");
            //}

            // if else
            //bool isAuthenticated = false;

            //if (isAuthenticated)
            //{
            //    Console.WriteLine("You are logged in.");
            //}
            //else
            //{
            //    Console.WriteLine("Please log in.");
            //}

            // ternary operator
            //string result = isAuthenticated ? "You are logged in." : "Please log in.";
            //Console.WriteLine(result);

            // switch statement
            //string userType = "admin";
            //switch (userType)
            //{
            //    case "admin":
            //        Console.WriteLine("Welcome, admin!");
            //        break;
            //    case "user":
            //        Console.WriteLine("Welcome, user!");
            //        break;
            //    default:
            //        Console.WriteLine("Unknown user type.");
            //        break;
            //}

            //// while loops
            //string[] names = { "PorkandVince", "John", "Vincent", "Zata" };

            //int x = 0;
            //while(x  < names.Length)
            //{
            //    Console.WriteLine(names[x]);
            //    x++;
            //};
            //Console.WriteLine();

            // do while
            //int i = 0;
            //do
            //{
            //    Console.WriteLine(names[i]);
            //    i++;
            //} while (i < names.Length); 
            //Console.WriteLine();

            // for loop
            //for (int j = 0; j < names.Length; j++)
            //{
            //    Console.WriteLine(names[j]);
            //}
            //Console.WriteLine();

            // foreach
            //var fruits = new[] { "Apple", "Banana" };

            //foreach(var fruit in fruits)
            //{
            //    Console.WriteLine(fruit);
            //}
        }
    }
}
