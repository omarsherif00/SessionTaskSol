using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionTask
{
    class Dog : Animal
    {
        public String Breed { get; set; }
        public Dog(string name, int age,String breed) : base(name, age)
        {
            Breed = breed;
        }


        public override void MakeSound()
        {
            Console.WriteLine($"{Name} say haw");
        }
        public override void DisplayAnimalDetails()
        {
            Console.WriteLine($"Dog, Name: {Name}, Age: {Age}, Breed: {Breed}");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is running");
        }

        public void Play(string person)
        {
            Console.WriteLine($"{Name} is playing with {person}.");
        }

    }
}
