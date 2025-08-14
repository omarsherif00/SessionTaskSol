using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionTask
{
    public class Cat : Animal
    {
        public String Color { get; set; }
        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }


        public override void MakeSound()
        {
            Console.WriteLine($"{Name} say meow");
        }

        public override void DisplayAnimalDetails()
        {
            Console.WriteLine($"Cat, Name: {Name}, Age: {Age} , Color: {Color}");
        }
    }
}
