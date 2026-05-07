using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases2
{
    public class Cola
    {
        public Nodo primero = null;
        public Nodo ultimo = null;
        public void Encolar1(Persona persona)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = persona;
            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            if(persona.prioridad == 1)
            {
                if(primero.dato.prioridad == 0)
                {
                    nuevo.siguiente = nuevo;
                    primero = nuevo;
                }
                else
                {
                    Nodo temp = primero;
                    while(temp.siguiente != null && temp.siguiente.dato.prioridad == 1)
                    {
                        temp = temp.siguiente; 
                    }
                    nuevo.siguiente = temp.siguiente;
                    temp.siguiente = nuevo;
                }
                
            }
            else //Prioridad 0
            {
                ultimo.siguiente = nuevo;
                ultimo = nuevo;
            }
        }
        public string Desencolar1()
        {
            if(primero == null)
            {
                Console.WriteLine("Cola vacia");
            }
            string elemento = primero.dato.Nombre;
            Console.WriteLine($"Persona atendida {}");
            primero = primero.siguiente;
            return elemento;
        }
        public void Mostrar1()
        {
            Nodo temp = primero;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
        }
        public int Peek()
        {

        }
    }
}
