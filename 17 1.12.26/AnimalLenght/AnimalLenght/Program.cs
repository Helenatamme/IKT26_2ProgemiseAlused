namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");

            string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            int longerName = animalName[0].Length;
            string LongerNameString = animalName[0];
            for (int i = 0; i < animalName.Length; i++)
            {
                if(longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    LongerNameString = animalName[i];
                }
                int animalLenght = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLenght);
                Console.WriteLine();
            }
            Console.WriteLine("Pikim nimi oli {0} ja mille nime pikkus oli: {1}", LongerNameString, longerName);
            
        }
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }

}
