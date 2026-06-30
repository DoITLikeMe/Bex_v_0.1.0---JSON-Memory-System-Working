using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bex_v_0._1._0
{
    internal class BexMemory
    {
     public User user { get; set; }
        public string mood { get; set; }
        public List<string> notes { get; set; }

    }

    public class User
    {
        public string name { get; set; }
        public int age { get; set; }
        public List<string> interests { get; set; }
    }
}
