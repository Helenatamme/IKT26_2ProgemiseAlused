namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");

            //näide 1
            var cities = Tuple.Create("Tallin", " Pariis", "Rooma", "London", "Helsinki");

            //Tuple all on viis erinevat väärtust ja sellepärast saab antud
            //juhul viis itemit sisestadad
            Console.WriteLine("Euroopa linn: " + cities.Item3);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallin", " Pariis", "Rooma", "London", "Helsinki" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine(" Euroopa Linnad:" + city[i]);
            }
            //For loopi abil kuvatakse kõik city muutuja all olevad väärtused kontrolli.
            //Kui lisan [],siis see tähendab, et muutuja on massiiv e array
            Console.WriteLine("-----------------------------");

            //näide 3
            Console.WriteLine("Euroopa linn" + city[2]);
            Console.WriteLine("-----------------------------");

            //näide 4
            Random number = new Random();
            int randomNumber = number.Next(0, 4);
            Console.WriteLine("Euroopa linn: " + city[randomNumber]);
        }
    }
}
