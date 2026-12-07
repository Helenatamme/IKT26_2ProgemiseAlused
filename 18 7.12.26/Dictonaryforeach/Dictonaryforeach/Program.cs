namespace Dictonaryforeach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictonary ja Foreach");

            var domains = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },

            };
            int i = 0;
            foreach(var domain in domains)
            {
                i++;
                Console.WriteLine($"{domain.Key} - {domain.Value}- {i}");
            }
            int j = 0;
            foreach(var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}
