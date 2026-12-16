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
                darky.Add(text);
            }
            foreach(string darek in darky)
            {
                Console.WriteLine(darek);
            }
    
         


        }
    }
}
