namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordReader välja

            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            int LineNumber = 1;


            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    while(sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        int MarkNumber = line.Count();


                        //tahan et iga rea ees oleks reanumber
                        //ma tahan näha iga rea taga tähemärkide arvu
                        //mida peaks tegema, et hakkaks kuvama faili sisu konsoolis
                        Console.WriteLine(LineNumber+ " "+line + " " + MarkNumber);

                        LineNumber++;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
