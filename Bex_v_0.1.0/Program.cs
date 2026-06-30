using System.Security.Cryptography.X509Certificates;

namespace Bex_v_0._1._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bex = new BexCore();
            
            bex.LoadMemory();
            bex.PrintMemory();

            Console.WriteLine("Please give me a note: ");
            string? note = Console.ReadLine();
            bex.AddNote(note);
            bex.SaveMemory();
            Console.WriteLine("Memory saved successfully! :D");
        }
    }
}
