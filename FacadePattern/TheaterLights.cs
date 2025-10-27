using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacadePattern
{
    internal class TheaterLights
    {
        public void On()
        {
            Console.WriteLine("Licht aan");
        }

        public void Off()
        {
            Console.WriteLine("Licht uit");
        }

        public void Dim(int value)
        {
            Console.WriteLine("Licht niveau op:" + value);
        }
    }
}
