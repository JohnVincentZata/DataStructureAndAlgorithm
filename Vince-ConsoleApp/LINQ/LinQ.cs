using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Vince_ConsoleApp.LINQ
{
    public class LinQ
    {

        public static void LinQMain()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // Using LINQ to filter even numbers
            var evenNumbers = numbers.Where(n => n % 2 == 0);
            Console.WriteLine("Even Numbers:");
            foreach (var number in evenNumbers)
            {
                Console.WriteLine(number);
            }

            // Using LinQ to filter odd numbers
            var oddNumbers = numbers.Where(n => n % 2 != 0);
            Console.WriteLine("Odd Numbers:");
            foreach (var number in oddNumbers)
            {
                Console.WriteLine(number);
            }
        }

        public static void LinkedListLinQ()
        {
            LinkedList<string> names = new LinkedList<string>(new[]
            {
                "John", "Doe", "Jane", "Michael", "Anna", "Mike", "Jenny"
            });

            var jNames = names.Where(name => name.StartsWith("J"))
                .Select(name => name.ToUpper());

            Console.WriteLine("Names starting with J: ");
            foreach (var name in jNames)
            {
                Console.WriteLine(name);
            }

        }

        public static void Hello()
        {
            List<string> sentences = new List<string>
            {
                "hello world",
                "hi there",
                "greetings",
                "greetings my lord",
                "hello C#",
                "good morning"
            };

            var helloSentences = sentences.Where(s => s.Contains("hello"))
                .Select(s => s.ToUpper()); // select is like a map in js

            foreach (var sentence in helloSentences)
            {
                Console.WriteLine(sentence);
            }

        }

        public static void Sorting()
        {
            List<int> nums = new List<int>
            {
                10, 20, 40, 100, 200, 500
            };

            var sortedNums = nums.OrderBy(x => x).ToList();

            foreach (var num in sortedNums)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine();
            var sortedNumsDesc = nums.OrderByDescending(x => x).ToList();

            foreach(var num in sortedNumsDesc)
            {
                Console.WriteLine(num);
            }
        }

        public static void Math()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

            var countEven = numbers.Count(n => n % 2 == 0);

            Console.WriteLine("even count: " + countEven);

            Console.WriteLine();

            var oddCount = numbers.Count(n => n % 2 != 0);
            Console.WriteLine("odd count: " + oddCount);

            int total = numbers.Sum();
            double average = numbers.Average();
            int largest = numbers.Max();
            int smallest = numbers.Min();

            Console.WriteLine();
            Console.WriteLine("Sum: " + total);
            Console.WriteLine("Average: " + average);
            Console.WriteLine("Largest: " + largest);
            Console.WriteLine("Smallest: " + smallest);

        }

        public static void FirstLinq()
        {
            List<int> numbers = new List<int> { 2, 3, 4, 5, 7, 8, 9, 10, 20 };
            List<int> numbers2 = new List<int> { 1, 3, 5, 7, 9, 11 };

            var firstEven = numbers2.FirstOrDefault(n => n % 2 == 0); // recommend to use it return null(default) if no found

            Console.WriteLine("First even: " + firstEven);

            Console.WriteLine();

            var secondEven = numbers.First(n => n % 2 == 0); // problem if no even it will cause error
            Console.WriteLine("Second: " + secondEven);

        }

        public static void SingleLinq()
        {
            List<int> numbers = new List<int> { 2, 3, 4, 5, 7, 8, 9, 10, 20 };
            List<int> numbers2 = new List<int> { 1, 3, 5, 7, 9, 11 };

            var firstEven = numbers2.Single(n => n % 2 == 0); // Single throws an error if more than one match — use carefully.
            var secondEven = numbers.SingleOrDefault(n => n % 2 == 0);

            Console.WriteLine("First even: " + firstEven);
            Console.WriteLine();
            Console.WriteLine("Second: " + secondEven);

        }

        public static void Conditions()
        {
            List<int> numbers = new List<int> { 2, 3, 4, 5, 7, 8, 9, 10, 20 };
            List<int> numbers2 = new List<int> { 1, 3, 5, 7, 9, 11 };

            //bool hasEven = numbers.Where(n => n % 2 == 0).Any(); // or
            bool hasEven = numbers.Any(n => n % 2 == 0); // ANY -  Returns true if any element matches the condition.

            Console.WriteLine(hasEven);

            bool hasOdd = numbers.All(n => n % 2 != 0); // ALL - Returns true if all elements match the condition.

            Console.WriteLine(hasOdd);

        }

        public static void CombineAndGettingUniqueItems()
        {
            List<int> numbers = new List<int> { 2, 2, 3, 4, 5, 6 };

            // can be used for checking duplicates
            var uniqueNumbers = numbers.Distinct(); // DISTINCT - Removes duplicates.

            foreach (var n in  uniqueNumbers)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine();
            List<int> numbers2 = new List<int> { 1, 3, 5, 7, 9, 11 };
            var both = numbers.Union(numbers2); // UNION - Combines two collections and removes duplicates.
            var except = numbers2.Except(numbers); // EXCEPT - Returns elements from the first collection that are not in the second collection.
            var intersect = numbers2.Intersect(numbers); // INTERSECT - Returns elements that are common to both collections.

            foreach (var n in both)
            {
                Console.WriteLine("Union: " + n);
            }
            Console.WriteLine();
            foreach (var n in except)
            {
                Console.WriteLine("Except: " + n);
            }
            Console.WriteLine();
            foreach (var n in intersect)
            {
                Console.WriteLine("Intersect: " + n);
            }
        }

        public class Person
        {
            public string Name { get; set; }
            public string City { get; set; }
        }

        public static void Grouping()
        {
            // Create a list of Person objects
            List<Person> people = new List<Person>
            {
                new Person { Name = "Alice", City = "New York" },
                new Person { Name = "Bob", City = "Los Angeles" },
                new Person { Name = "Charlie", City = "New York" },
                new Person { Name = "David", City = "Chicago" },
                new Person { Name = "Eve", City = "Los Angeles" }
            };

            // Group by City
            var grouped = people.GroupBy(p => p.City);

            // Display grouped results
            foreach (var group in grouped)
            {
                Console.WriteLine($"City: {group.Key}");
                foreach (var person in group)
                    Console.WriteLine($" - {person.Name}");
            }
        }

        public static void Practice1() // removing or filtering the user input
        {
            LinkedList<string> fruits = new LinkedList<string>(new[]
            {
                "apple",
                "banana",
                "cherry",
                "grape",
                "pineapple",
                "mango",
                "orange",
            });

            Console.WriteLine("Enter a fruit to exclude:");
            string input = Console.ReadLine();

            // Apply LINQ filter(exclude strings containing input)
            var filtered = fruits.Where(f => !f.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();

            Console.WriteLine("Fruits after filtering:");
            //foreach (var fruit in filtered.Take(2)) // this is to show only 2 items
            foreach (var fruit in filtered) // this is to show only 2 items
            {
                Console.WriteLine(fruit);
            }

            // show which ones got removed
            var removed = fruits.Where(f => f.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();

            Console.WriteLine();
            if (removed.Any())
            {
                Console.WriteLine("Removed fruits:");
                foreach (var fruit in removed)
                {
                    Console.WriteLine(fruit);
                }
            }
        }

        public static void Practice2() // dictionary in C# (like hashmap)
        {
            // Convert a list to a dictionary(HashMap-style)
            var fruits = new List<string>
            {
                "apple",
                "banana",
                "cherry",
                "grape",
                "pineapple",
                "mango",
                "orange",
                "kiwi"
            };

            var fruitMap = fruits.ToDictionary(
                key => key,
                value => value.Length
            );

            foreach (var kv in fruitMap)
            {
                Console.WriteLine($"Fruit: {kv.Key}, Length: {kv.Value}");
            }

            Console.WriteLine();
            var filteredMap = fruits
                    .Where(f => f.Contains("i")) // only words with i'
                    .ToDictionary(f => f, f => f.Length);

            foreach(var kv in filteredMap)
            {
                Console.WriteLine($"Filtered Fruit: {kv.Key}, Length: {kv.Value}");
            }
        }

        public static void Practice3()
        {
            //Get Which Items Are Duplicated (LINQ Style)
            List<string> names = new List<string>
            {
                "John", "Jane", "Mike", "John", "Anna", "Jane"
            };

            var duplicates = names
                .GroupBy(name => name)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            Console.WriteLine("Duplicate names:");
            foreach (var name in duplicates)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine();
            // checks if theres a duplicate boolean
            List<int> numbers = new List<int> { 1, 2, 3, 4, 2, 5 };

            bool hasDuplicates = numbers.Count != numbers.Distinct().Count();

            Console.WriteLine(hasDuplicates); // Output: True


            Console.WriteLine();
            //Count How Many Times Each Item Appears
            var frequency = names
                            .GroupBy(n => n)
                            .Select(g => new { Name = g.Key, Count = g.Count() })
                            .ToList();

            foreach (var item in frequency)
            {
                Console.WriteLine($"{item.Name} appears {item.Count} time(s)");
            }

        }
    }
}
