using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet_registry
{
    internal class Dog : Animal
    {
        public Dog(string name, int age) : base(name, age, "Cachorro")
        {
        }

        public override int GetFee()
        {
            return 50 + base.Age * 10;
        }
    }
}
