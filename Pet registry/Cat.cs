using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet_registry
{
    internal class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age, "Gato")
        {
        }

        public override int GetFee()
        {
            return 40 + base.Age * 5;
        }
    }
}
