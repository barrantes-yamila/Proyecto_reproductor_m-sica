using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Detallitos
{
    public class Arbolito
    {
        public nodo_arbol raiz_principal = null;
        public void Insertar(ref nodo_arbol raiz, int id, string nombre)
        {
            if (raiz == null)
            {
                raiz = new nodo_arbol { id = id, nombre = nombre };
            }
            else if (id < raiz.id)
            {
                Insertar(ref raiz.izquierdo, id, nombre);
            }
            else if (id > raiz.id)
            {
                Insertar(ref raiz.derecho, id, nombre);
            }
            else
            {
                System.Console.WriteLine("ID ya existe.");
            }
        }

        public nodo_arbol BuscarPorNombre(nodo_arbol raiz, string nombre)
        {
            if(raiz == null) return null;
            if (raiz.nombre == nombre) return raiz;
            var izq = BuscarPorNombre(raiz.izquierdo, nombre);
            return izq ?? BuscarPorNombre(raiz.derecho, nombre);
        }
        public nodo_arbol BuscarPorId(nodo_arbol raiz, int id)
        {
            if (raiz == null) return null;
            if (raiz.id == id) return raiz;
            if (id < raiz.id) return BuscarPorId(raiz.izquierdo, id);
            return BuscarPorId(raiz.derecho, id);
        }
        private nodo_arbol BuscarMenor(nodo_arbol raiz)
        {
            while (raiz.izquierdo != null) raiz = raiz.izquierdo;
            return raiz;
        }
        private nodo_arbol BuscarMayor(nodo_arbol raiz)
        {
            while (raiz.derecho != null) raiz = raiz.derecho;
            return raiz;
        }
        private void eliminar(ref nodo_arbol raiz, int id)
        {
            if (raiz == null) return;

            if (id < raiz.id)
                eliminar(ref raiz.izquierdo, id);
            else if (id > raiz.id)
                eliminar(ref raiz.derecho, id);
            else
            {
                if (raiz.izquierdo == null && raiz.derecho == null)
                {
                    raiz = null;
                }
                else if (raiz.izquierdo != null && raiz.derecho == null)
                {
                    var temp = BuscarMayor(raiz.izquierdo);
                    (temp.id, raiz.id) = (raiz.id, temp.id);
                    (temp.nombre, raiz.nombre) = (raiz.nombre, temp.nombre);
                    eliminar(ref raiz.izquierdo, id);
                }
                else
                {
                    var temp = BuscarMenor(raiz.derecho);
                    (temp.id, raiz.id) = (raiz.id, temp.id);
                    (temp.nombre, raiz.nombre) = (raiz.nombre, temp.nombre);
                    eliminar(ref raiz.derecho, id);
                }
            }

        }
        public void EliminarPorId(int id)
        {
            eliminar(ref raiz_principal, id);
        }
        public void MostrarEnListBox(ListBox lb)
        {
            lb.Items.Clear();
            MostrarRec(raiz_principal, lb);
        }
        private void MostrarRec(nodo_arbol nodo, ListBox lb)
        {
            if (nodo != null)
            {
                MostrarRec(nodo.izquierdo, lb);
                lb.Items.Add($"{nodo.nombre} (ID: {nodo.id})");
                MostrarRec(nodo.derecho, lb);
            }
        }

    }
}
