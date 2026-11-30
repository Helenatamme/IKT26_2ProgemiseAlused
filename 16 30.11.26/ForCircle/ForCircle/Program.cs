namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ring");

            double radius;
            double thickness = 0.4;
            char symbol = '*';

            double raadius2 = double.Parse(Console.ReadLine());
            double pindala2 = Math.PI * (raadius2 * raadius2);
            double ümbermõõt2 = 2 * Math.PI* raadius2;

            Console.WriteLine("Ringi pindala: " + pindala2);
            Console.WriteLine("Ringi ümbermõõt: " + ümbermõõt2);


            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - thickness, r0ut = radius + thickness;

            for (double y = radius; y  >= -radius; --y)
            {
                for (double x = -radius; x < r0ut; x+= 0.5)
                {
                    double value = x * x + y * y;
                    if(value >= rIn * rIn && value <= r0ut * r0ut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
