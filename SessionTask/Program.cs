namespace SessionTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zoo myZoo = new Zoo("the Zoo", 5);

            
            Dog dog1 = new Dog("Zeco", 8, "Husky");
            Cat cat1 = new Cat("jerry", 5, "Grey");

           
            myZoo.AddAnimal(dog1);
            myZoo.AddAnimal(cat1);

         
            myZoo.ShowAllAnimals();

            dog1.Play();
            dog1.Play("Omar");

        }
    }
}
