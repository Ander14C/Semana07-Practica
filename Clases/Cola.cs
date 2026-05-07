using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        public void Encolar(string d)
        {
            Nodo nuevo = new Nodo(d);
            nuevo.dato = d;
            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                ultimo = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodo temp = primero;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
        }
        public string Desencolar()
        {
            if(primero == null)
            {
                Console.WriteLine("Cola vacia");
            }
            string elemento = primero.dato;
            primero = primero.siguiente;
            if(primero == null)
            {
                ultimo = null;
            }
            return elemento;
        }
        public string Peek()
        {
            if (primero == null)
            {
                return "Cola vacía";
            }
            return primero.dato;
        }
        
    }
}
