using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe
{
    class Chef
    {
        public void makePasta()
        {
            Console.WriteLine("The chef makes Pasta!");
        }
        public void makeSalad()
        {
            Console.WriteLine("The chef makes Salad!");
        }
        public virtual void makeSpecialDish()
        {
            Console.WriteLine("The chef makes Biryani with Soyabeans!");
        }
    }
}
