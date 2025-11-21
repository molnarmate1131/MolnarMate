using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] szamok = new int[100];
            Random rnd = new Random();

            for (int i = 0; i < szamok.Length; i++) ;
            {
                int i = 0;
                szamok[i] = rnd.Next(-50, +50);
            }
            if (szamok[i] > rnd ) ;
            {
                rnd++;
            }
        }
    }
}
