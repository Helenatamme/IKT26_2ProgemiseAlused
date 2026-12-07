namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var domains = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },

            };
            //Küsi kasutajalt riigikoodi.
            //Kui koodi on sõnastikus, kuva vastava riigi nimi.
            //Kui koodi ei leidu, kuva teade: "Sellist riiki ei leitud"
            //Kuva foreach-tsükliga kõik riigikoodid ja riikide nimed.
            Console.WriteLine("Sisesta riigikood: ");
            string code = Console.ReadLine();
            

            if(domains.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + domains[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei leitud");
            }
            
        }
    }
}
