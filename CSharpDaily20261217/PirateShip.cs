using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261217
{
    public class PirateShip
    {
        public string Name { get; set; }
        public string Captain { get; set; }
        public int NumberOfCannons { get; set; }

        public PirateShip(string name, string captain)
        {
            Name = name;
            Captain = captain;
        }
    }
}
