using System.ComponentModel.Design;

namespace GeomeetrilineTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kas Püramiid,Ristkülik,Ruut,Trapets");
            string input = Console.ReadLine();
            
            if (input == "Püramiid")
            {
                Püramiid();
                Ristkülik();
                Ruut();
                Trapets();
                
            }
            else
            {
                Console.WriteLine("Pole sellist valikus");
            }
        }
        static void Püramiid()
        {
            Console.WriteLine("Püramiid");
            Console.WriteLine("Kirjuta a väärtus.");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta b väärtus.");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta c väärtus.");
            int c = int.Parse(Console.ReadLine());

            int ümbermõõt = a + b + c;
            Console.WriteLine("Ümbermõõt on: " + ümbermõõt);

            Console.WriteLine("Kui mitu rida soovid: ");
            int i, j, rows;
            rows = Convert.ToInt32(Console.ReadLine());

            for (i = 1; i <= rows; i++)
            {
                for (j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            int täispindala = a * a + 2 * (a * b);

            Console.WriteLine("3D täis pindala on: " + täispindala);
        }
        static void Ristkülik()
        {
            Console.WriteLine("Ristkülik");

            Console.WriteLine("Kirjuta a väärtus.");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta b väärtus.");
            int b = int.Parse(Console.ReadLine());

            int pindala = a * b;
            Console.WriteLine("Pindala on: " + pindala);

            Console.WriteLine("Kui mitu rida soovid: ");
            double row = double.Parse(Console.ReadLine());
            Console.WriteLine("Kui lai: ");
            double width = double.Parse(Console.ReadLine());
            Console.WriteLine("Kui kõrge: ");
            double height = double.Parse(Console.ReadLine());

            for (row = 1; row >= width; row++)
            {
                for (int column = 1; column <= height; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                    int ümbermõõt = 2 * (a + b);

                    Console.WriteLine("Ümbermõõt on: " + ümbermõõt);
                }
                
            }

        }

        static void Ruut()
        {
            Console.WriteLine("Ruut");

            Console.WriteLine("Kirjuta a väärtus.");
            int a = int.Parse(Console.ReadLine());

            int pindala = a * a;
            Console.WriteLine("Pindala on: " + pindala);

            Console.WriteLine("Kui mitu rida soovid: ");
            double row = double.Parse(Console.ReadLine());
            Console.WriteLine("Kui lai: ");
            double width = double.Parse(Console.ReadLine());
            Console.WriteLine("Kui kõrge: ");
            double height = double.Parse(Console.ReadLine());

            for (row = 1; row <= width; row++)
            {
                for (int column = 1; column <= height; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }

            }
            int ümbermõõt = 4 * a;

            Console.WriteLine("Ümbermõõt on: " + ümbermõõt);
        }

        static void Trapets()
        {
            Console.WriteLine("Trapets");

            Console.WriteLine("Kirjuta alus 1 väärtus.");
            int alus1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta alus2 väärtus.");
            int alus2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta c väärtus.");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta d väärtus.");
            int d = int.Parse(Console.ReadLine());

            Console.WriteLine("Kirjuta kõrgus.");
            int kõrgus = int.Parse(Console.ReadLine());

            int pindala = ((alus1 + alus2) * kõrgus);
            Console.WriteLine("Pindala on: " + pindala);

            int ümbermõõt = alus1 + alus2 + c + d;

            Console.WriteLine("Ümbermõõt on: " + ümbermõõt);
        }
                
    }
}
