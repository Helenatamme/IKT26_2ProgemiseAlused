namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");

            //teha menüü, kus on neli valikut
            //for loop, while loop, liitmine ja vanuse küsimine
            //Kui teed ühe valiku, siis viib vastava meetodi juurde
            //Kasutada if ja else

            Console.WriteLine("1. For Loop");
            Console.WriteLine("2. While Loop");
            Console.WriteLine("3.Liitmine");
            Console.WriteLine("4. Vanuse küsimine");
            string choice = Console.ReadLine();

            if(choice == "1")
            {
                ForLoop();
            }
            else if(choice =="2")
            {
                WhileLoop();
            }
            static void ForLoop()
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("Tere tulemast for loop");
                }
            }
            static void WhileLoop()
            {
                int i = 0;
                do
                {
                    Console.WriteLine("While loop");
                    i++;
                } while (i < 3);
            }
        }

    }
}
