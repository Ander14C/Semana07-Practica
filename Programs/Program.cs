using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programs
{
    public class Program
    {
        static void Main(string[] args)
        {

            Cola c = new Cola();
            c.Encolar("Hola");
            c.Encolar("Hola1");
            c.Encolar("Hola2");
            c.Encolar("Hola3");
            c.Mostrar();

            Console.WriteLine("-------------");

            Console.WriteLine("-------------");
            c.Desencolar();
            c.Desencolar();
            c.Mostrar();
            Console.WriteLine("-------------");
            Console.WriteLine(c.Peek());// Mostrar el primer elemento sin eliminarlo
        }
    }
}
