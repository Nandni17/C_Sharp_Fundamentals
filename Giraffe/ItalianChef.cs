using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe
{
    class ItalianChef : Chef
    {
        public override void makeSpecialDish()
        {
            Console.WriteLine("The chef makes Italian Biryani!");
        }
        public void makePaneer()
        {
            Console.WriteLine("The Italian chef makes Paneer!");
        }
    }
}
