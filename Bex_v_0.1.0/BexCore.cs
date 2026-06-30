using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bex_v_0._1._0
{
    internal class BexCore
    {
        private string _path= "data.json";
        public BexMemory Memory { get; set; }

        public void LoadMemory()
        {
            string json = File.ReadAllText(_path);
            Memory = JsonSerializer.Deserialize<BexMemory>(json);
        }

        public void SaveMemory()
        {
           string json = JsonSerializer.Serialize(Memory, new JsonSerializerOptions
           {    
               WriteIndented = true 
           });
            File.WriteAllText(_path, json);
        }

        public void PrintMemory()
        {
            Console.WriteLine("=== BEX's Memory ===");
            Console.WriteLine($"Name: {Memory.user.name}" );
            Console.WriteLine($"Age: {Memory.user.age}");
            Console.WriteLine($"Mood: {Memory.mood}");

            Console.WriteLine("Interests: ");
            foreach (var i in Memory.user.interests)
            {
                Console.WriteLine($"- {i}");
            }

        }

        public void AddNote(string note)
        {
            Memory.notes.Add(note);
        }
    }
}
