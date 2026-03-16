using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_OOP
{
    internal class seatLocation : ICloneable
    {
        public char Row { get; set; }
        public int Number { get; set; }
        public seatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }
        public override string ToString()
        {
            return $"{Row}{Number}";
        }
        public object Clone()
        {
            return new seatLocation(Row , Number);
        }
    }
}
