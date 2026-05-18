using System;
using System.Collections.Generic;

namespace ZooProject
{
    // Basklass för alla djur 
    public class Animal
    {
        // variabler (sparar info om djuret)
        public string Name;
        public string Species;
        public string Diet;
        public string Environment;
        public int Age;

        // konstruktor (körs när man skapar ett djur)
        public Animal(string name, string species, string diet, string environment, int age)
        {
            Name = name;
            Species = species;
            Diet = diet;
            Environment = environment;
            Age = age;
        }

        // skriver ut info om djuret
        public virtual string GetInfo()
        {
            return "Namn: " + Name +
                   ", Art: " + Species +
                   ", Ålder: " + Age +
                   ", Kost: " + Diet +
                   ", Miljö: " + Environment;
        }
    }

    //  Däggdjur 
    public class Mammal : Animal
    {
        public string FurType; // t.ex. kort, lång

        public Mammal(string name, string species, string diet, string environment, int age, string furType)
            : base(name, species, diet, environment, age)
        {
            FurType = furType;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Typ: Däggdjur, Päls: " + FurType;
        }
    }

    //  Fågel 
    public class Bird : Animal
    {
        public bool CanFly; // true eller false

        public Bird(string name, string species, string diet, string environment, int age, bool canFly)
            : base(name, species, diet, environment, age)
        {
            CanFly = canFly;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Typ: Fågel, Kan flyga: " + CanFly;
        }
    }

    //  Reptil 
    public class Reptile : Animal
    {
        public bool IsVenomous; // om den är giftig

        public Reptile(string name, string species, string diet, string environment, int age, bool isVenomous)
            : base(name, species, diet, environment, age)
        {
            IsVenomous = isVenomous;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Typ: Reptil, Giftig: " + IsVenomous;
        }
    }

    //  Zoo (håller alla djur) 
    public class Zoo
    {
        // lista med djur
        public List<Animal> animals = new List<Animal>();

        // lägger till djur
        public void AddAnimal(Animal a)
        {
            animals.Add(a);
            Console.WriteLine("Djur tillagt!");
        }

        // visar alla djur
        public void ShowAll()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("Inga djur finns.");
            }

            for (int i = 0; i < animals.Count; i++)
            {
                Console.WriteLine(animals[i].GetInfo());
            }
        }

        // enkel sökning
        public void Search()
        {
            Console.WriteLine("Skriv något att söka på:");
            string text = Console.ReadLine();

            for (int i = 0; i < animals.Count; i++)
            {
                if (animals[i].Species == text ||
                    animals[i].Diet == text ||
                    animals[i].Environment == text)
                {
                    Console.WriteLine(animals[i].GetInfo());
                }
            }
        }
    }

    // Huvudprogram 
    class Program
    {
        static void Main(string[] args)
        {
            Zoo zoo = new Zoo();

            // några startdjur
            zoo.AddAnimal(new Mammal("Leo", "Lejon", "Kött", "Savann", 5, "Kort"));
            zoo.AddAnimal(new Bird("Kalle", "Anka", "Allätare", "Vatten", 2, true));
            zoo.AddAnimal(new Reptile("Ormen", "Orm", "Kött", "Skog", 3, true));

            bool run = true;

            // meny-loop
            while (run)
            {
                Console.WriteLine("\n1. Visa djur");
                Console.WriteLine("2. Lägg till djur");
                Console.WriteLine("3. Sök djur");
                Console.WriteLine("4. Avsluta");

                string val = Console.ReadLine();

                if (val == "1")
                {
                    zoo.ShowAll();
                }
                else if (val == "2")
                {
                    Console.WriteLine("Välj typ: 1=däggdjur, 2=fågel, 3=reptil");
                    string typ = Console.ReadLine();

                    Console.Write("Namn: ");
                    string name = Console.ReadLine();

                    Console.Write("Art: ");
                    string species = Console.ReadLine();

                    Console.Write("Kost: ");
                    string diet = Console.ReadLine();

                    Console.Write("Miljö: ");
                    string env = Console.ReadLine();

                    Console.Write("Ålder: ");
                    int age = int.Parse(Console.ReadLine());

                    if (typ == "1")
                    {
                        Console.Write("Pälstyp: ");
                        string fur = Console.ReadLine();
                        zoo.AddAnimal(new Mammal(name, species, diet, env, age, fur));
                    }
                    else if (typ == "2")
                    {
                        Console.Write("Kan flyga (true/false): ");
                        bool fly = bool.Parse(Console.ReadLine());
                        zoo.AddAnimal(new Bird(name, species, diet, env, age, fly));
                    }
                    else if (typ == "3")
                    {
                        Console.Write("Är giftig (true/false): ");
                        bool venom = bool.Parse(Console.ReadLine());
                        zoo.AddAnimal(new Reptile(name, species, diet, env, age, venom));
                    }
                }
                else if (val == "3")
                {
                    zoo.Search();
                }
                else if (val == "4")
                {
                    run = false;
                }
            }
        }
    }
}