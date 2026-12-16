namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");
            List<string> darky = new List<string>();
            Console.WriteLine("Co Jezisek nadeli?");
            string text = "9";
            while (text  != "")
            {
                text = Console.ReadLine();
                if (text != "")
                {
                    darky.Add(text);
                }
            }
            int counter = 1;
            foreach(string darek in darky)
            {
                Console.WriteLine(counter + ". " + darek);
                counter++;
            }
            Console.WriteLine("Celkovy pocet darku: " + darky.Capacity);
    
         


        }
    }
}
