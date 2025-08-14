using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionTask
{
    public abstract class Animal:Ifeedable
    {
        public string Name { get; set; }
        public int Age { get; set; }

        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public abstract void MakeSound();

        public virtual void DisplayAnimalDetails()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }

        public void feed()
        {
           Console.WriteLine($"{Name} is feeding");
        }

    }
}
