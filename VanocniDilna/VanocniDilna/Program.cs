namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");
            List<string> darky = new List<string>();
            List<double> ceny = new List<double>();
            string text = "9";
            while (text  != "")
            {
                Console.WriteLine("Co Jezisek nadeli?");
                text = Console.ReadLine();
                if (text != "")
                {
                    darky.Add(text);
                    bool a = true;
                    while (a == true)
                    {
                        a = false;
                        Console.WriteLine("Kolik bude cena tohoto darku?");
                        string cena = Console.ReadLine();
                        try
                        {
                            double cena1 = Convert.ToDouble(cena);
                        }
                        catch
                        {
                            Console.WriteLine("Zadana hodnota neni cislo. Pro pokracovani stisknete libovolnou klavesu...");
                            Console.ReadKey();
                            a = true;

                        }
                    }
                }
                

            }
            int counter = 1;
            foreach(string darek in darky)
            {
                Console.WriteLine(counter + ". " + darek);
                counter++;
            }
            Console.WriteLine("Celkovy pocet darku: " + darky.Capacity);
            Console.ReadLine();

    
         


        }
    }
}
