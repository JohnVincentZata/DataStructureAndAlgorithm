using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vince_ConsoleApp.Models;


public class PackageExam
{
    public static void Exam()
    {
        //List<Package> package = new List<Package>{
        //    new Package { Id = "P1", Weight = 3 },
        //    new Package { Id = "P2", Weight = 5 },
        //    new Package { Id = "P3", Weight = 7 },
        //    new Package { Id = "P4", Weight = 2 },
        //};

        // sample data: [{ Id = "P1", Weight = 3 },{ Id = "P2", Weight = 5 },{ Id = "P3", Weight = 7 },{ Id = "P4", Weight = 2 }]

        Console.WriteLine("Interview Exam: ");
        string input = Console.ReadLine();

        List<Package> package = ParsePackages(input);
        List<Package> sortedPackages = ProcessPackages(package);

        foreach (Package p in sortedPackages)
        {
            Console.WriteLine($"Package ID: {p.Id}, Weight: {p.Weight}");
        }
        // the output prints the sorted packages by weight
        // exam wants to process first the lightweight package
    }

    public static List<Package> ProcessPackages(List<Package> packages)
    {
        return packages.OrderBy(p => p.Weight).ToList();
    }

    public static List<Package> ParsePackages(string input)
    {
        var packages = new List<Package>();

        // Clean input string
        input = input.Trim('[', ']', ' '); // this removes the objects in array to be split
                                            // { Id = "P1", Weight = 3 },{ Id = "P2", Weight = 5 },{ Id = "P3", Weight = 7 },{ Id = "P4", Weight = 2 }

        // Split each object
        string[] objects = input.Split(new[] { "},{" }, StringSplitOptions.RemoveEmptyEntries);
        /* so it will look like this
            { Id = "P1", Weight = 3 },
            { Id = "P2", Weight = 5 },
            { Id = "P3", Weight = 7 },
            { Id = "P4", Weight = 2 }
        */

        // so we can now process each objects
        foreach (string obj in objects)
        {
            string clean = obj.Replace("{", "").Replace("}", "").Trim();
            string[] kvp = clean.Split(',');

            // the value of parts :
            /*
                [
                    "Id = "P1"",
                    " Weight = 3"
                ]
            */

            string id = kvp[0].Split('=')[1].Trim().Trim('"'); // gets the value of id
            int weight = int.Parse(kvp[1].Split('=')[1].Trim()); // gets the value of weight

            packages.Add(new Package { Id = id, Weight = weight });
        }

        return packages;
    }
}