using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ObjectCounter count1 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter count2 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter count3 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter count4 = new ObjectCounter();
            ObjectCounter.Show();
            Console.ReadKey();
        }
    }
}
