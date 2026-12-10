using System;
using System.Collections.Generic;

namespace GreenRootsProduceManagement
{

    public class Produce {

        public string Name { get; set; }
        public double WeightKg { get; set; }

        public string Category { get; set; }

        public Produce(string name, double WeightKg, string Category)
        {
            Name = name;
            WeightKg = WeightKg;
            Category = Category; 

        }
    }

    public class Depot {
        private Dictionary<string, List<Produce>> sections;
        private const int capacity = 4;

        public Depot() {

            sections = new Dictionary<string, List<Produce>>();
            sections.Add("Section 0", new List<Produce>());
            sections.Add("Section 1", new List<Produce>());
            sections.Add("Section 2", new List<Produce>());
        }

        public bool AddProduce(int sectionIndex, Produce produce)
        {
            string sectionName = $"Section {sectionIndex}";
            if (!sections.ContainsKey(sectionName))
                return false;

            if (sections[sectionName].Count >= capacity)
                return false;

            sections[sectionName].Add(produce);
            return true;
        }

        public void DisplayInventory() {
            
            Console.WriteLine("\n===Depot Inventory===");
            for (int i = 0; i < 3; i++) {

                string sectionName = $"Section {i}";
                Console.WriteLine($"{sectionName}: ");

                if (sections[sectionName].Count == 0) {
                    Console.WriteLine("(Empty)");

                }
                else {

                    foreach (var produce in sections[sectionName])
                    {
                        Console.WriteLine($"-Name: {produce.Name} , Weight: {produce.WeightKg}kg Category: {produce.Category}");
                    }
                }

            }


        }
    }

    class Program {

        static void Main(string[] args) {

           
;
            Depot depot = new Depot();
            int choice;
            do
            {
                Console.WriteLine("\nGreenRoots Produce Management System");
                Console.WriteLine("1. Add Produce");
                Console.WriteLine("2. Display Produce");
                Console.WriteLine("3. Exit");
                Console.WriteLine("Enter your choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        Console.WriteLine("Enter the produce name: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Enter the weight in (Kg): ");
                        string weightInput = Console.ReadLine();

                        if (!double.TryParse(weightInput, out double weight))
                        {

                            Console.WriteLine("Invalid weight. Please enter a valid number. ");
                            break;
                        }

                        Console.WriteLine("Enter category (e.g. Grain, vegatable, fruit: ");
                        string category = Console.ReadLine();
                        Console.WriteLine("Enter section number (0-2): ");
                        int sectionNumber = int.Parse(Console.ReadLine());

                        Produce produce = new Produce(name, weight, category);

                        if (depot.AddProduce(sectionNumber, produce))
                        {

                            Console.WriteLine($"Produce '{name} added to Section {sectionNumber} successfully. ");
                        }
                        else
                        {
                            Console.WriteLine($"Cannot add produce. Section {sectionNumber} may be full or invalid. ");
                        }
                        break;


                    case 2:
                        depot.DisplayInventory();
                        break;

                    case 3:
                        Console.WriteLine("Exiting system....Goodbye!");
                        break;


                    default:
                        Console.WriteLine("Invalid choice. Please try again. ");
                        break;

                }

            } while (choice != 3);
        }
    }
}













































































