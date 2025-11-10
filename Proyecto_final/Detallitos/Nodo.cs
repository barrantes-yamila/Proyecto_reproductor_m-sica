using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Detallitos
{
    public class Nodo
    {
        public string Nombre;
        public string Artista;
        public string Ruta;

        // Para lista circular doble :D
        public Nodo Siguiente;
        public Nodo Anterior;

        // Para cola :v
        public Nodo sig;
        public Nodo(string nombre, string artista, string ruta)
        {
            Nombre = nombre;
            Artista = artista;
            Ruta = ruta;
            Siguiente = null;
            Anterior = null;
            sig = null;
        }
        public override string ToString()
        {
            return $"{Artista} - {Nombre}";
        }     
    }
}
