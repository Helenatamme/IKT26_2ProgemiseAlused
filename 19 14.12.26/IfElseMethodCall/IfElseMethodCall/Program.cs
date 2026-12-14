namespace IfElseMethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //Teha meetod nimega Bike ja kutsuda see main meetodis välja 
            //Bike meetodis kuvab kirja, et see on bike või midagi muud

            Bike();
        }
        static void Bike()
        {
            Console.WriteLine("Kui tahad,siis kirjuta Bike");
            string input = Console.ReadLine();

            if (input == "Bike")
            {
                Console.WriteLine("See on Bike");
            }
            else
            {
                Console.WriteLine("See ei ole Bike");
            }
        }
    }
}
