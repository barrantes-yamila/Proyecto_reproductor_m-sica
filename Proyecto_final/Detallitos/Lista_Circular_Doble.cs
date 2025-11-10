using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Detallitos
{
    public class Lista_Circular_Doble
    {
        public Nodo primero = null;
        public Nodo ultimo = null;
        private Nodo actual = null; 

        public bool EstaVacia => primero == null;

        public void Agregar(Nodo cancion)
        {

            //2. enlazar el nodo
            if (primero == null)
            {
                primero = cancion;
                ultimo = cancion;
            }
            else
            {
                ultimo.Siguiente = cancion;
                cancion.Anterior = ultimo;
                ultimo = cancion;
            }
            //este codigo lo convierte en una lista circular
            ultimo.Siguiente = primero;
            primero.Anterior = ultimo;
            if (actual == null)
                actual = primero;
            else
                actual = cancion;
        }
      
        public Nodo Actual() => actual;

        public Nodo Siguiente()
        {
            if (actual != null)
                actual = actual.Siguiente;
            return actual;
        }

        public Nodo Anterior()
        {
            if (actual != null)
                actual = actual.Anterior;
            return actual;
        }
    }
}
