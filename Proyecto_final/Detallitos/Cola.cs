using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Detallitos
{
    public class Cola
    {     
        public Nodo frente = null;
        public Nodo final = null;
        public void Encolar(Nodo cancion)
        {
            if (frente == null)
            {
                frente = cancion;
                final = cancion;
            }
            else
            {
                final.sig = cancion; 
                final = cancion;   
            }
            final.sig = null;
        }
        public Nodo Desencolar()
        {
            if (frente != null)
            {
                Nodo cancion = frente;
                frente = frente.sig;
                cancion.sig = null;
                return cancion;
            }
            return null;
        }
        public Nodo MostrarFrente()
        {
            return frente;
        }
        public void ObtenerTodas(ListBox lb)
        {        
            Nodo actual = frente;
            while (actual != null)
            {
                lb.Items.Add(actual.Nombre);
                actual = actual.sig;
            }
        }
    }
}
