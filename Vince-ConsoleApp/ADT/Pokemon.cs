using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vince_ConsoleApp.ADT
{
    public class Pokemon
    {
        // this is what abstract data type is all about
        // representation
        public string Name { get; set; }
        public int Experience { get; set; }

        // operation
        public bool IsPokemon()
        {
            return true;
        }
    }
}
