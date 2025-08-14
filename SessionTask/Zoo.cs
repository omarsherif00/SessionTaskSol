using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionTask
{
    public class Zoo
    {
        public string Name { get; set; }

        private Animal[] animals;

        private int Index;

        public Zoo(string name, int capacity)
        {
            Name = name;
            animals = new Animal[capacity];
            Index = 0;
        }

        public void AddAnimal(Animal animal)
        {
            if (Index < animals.Length)
            {
                animals[Index] = animal;
                Index++;
                Console.WriteLine("Animal Added");
                Console.WriteLine("____________________");
            }
            else
            {
                Console.WriteLine($"The zoo is full");
            }
        }

        public void ShowAllAnimals()
        {
            Console.WriteLine("Animals in the Zoo");
            Console.WriteLine("------------------------------");
            for (int i = 0; i < Index; i++)
            {
                animals[i].DisplayAnimalDetails();
                animals[i].MakeSound();
                animals[i].feed();
                Console.WriteLine("------------------------------");
            }
        }
    }
}
