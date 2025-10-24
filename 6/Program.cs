using System;
namespace in46
{
    class Program
    {
        static void Main(string[] args)
        {
            string meddelande = "test123";
            Console.WriteLine("Skriv ett medelande");
            meddelande = Console.ReadLine();
            Console.WriteLine("Hur långt bort från vänster ska talet vara?");
            int rumm = Int32.Parse(Console.ReadLine());
            Console.Clear();
            for(int i = 0; i < meddelande.Length; i++)
            {
                string output = meddelande.Substring(i, 1);
                for(int j = 0; j < rumm; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine(output);
            }
        }
    }
}