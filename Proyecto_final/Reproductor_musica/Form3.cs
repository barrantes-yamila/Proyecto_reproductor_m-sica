using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Reproductor_musica.incio_usuarios;

namespace Reproductor_musica
{
    public partial class Mostrar_usuarios : Form
    {
        public Mostrar_usuarios()
        {
            InitializeComponent();
            DatosGlobales.arbolUsuarios.MostrarEnListBox(Lista_usuarios);
        }

        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txt_buscar.Text, out int id))
            {
                var usuario = DatosGlobales.arbolUsuarios.BuscarPorId(DatosGlobales.arbolUsuarios.raiz_principal, id);
                if (usuario != null)
                {
                    if (MessageBox.Show($"¿Eliminar a {usuario.nombre} (ID: {id})?", "Confirmar",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        DatosGlobales.arbolUsuarios.EliminarPorId(id);
                        DatosGlobales.arbolUsuarios.MostrarEnListBox(Lista_usuarios);
                        MessageBox.Show("Usuario eliminado.");
                    }
                }
                else
                {
                    MessageBox.Show("Usuario no encontrado.");
                }
            }
            else
            {
                MessageBox.Show("Ingresa un ID válido para eliminar.");
            }
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txt_buscar.Text, out int id))
            {
                var usuario = DatosGlobales.arbolUsuarios.BuscarPorId(DatosGlobales.arbolUsuarios.raiz_principal, id);
                if (usuario != null)
                {
                    MessageBox.Show($"Usuario: {usuario.nombre}\nID: {usuario.id}");
                }
                else
                {
                    MessageBox.Show("Usuario no encontrado.");
                }
            }
            else
            {
                MessageBox.Show("Ingresa un ID válido.");
            }
        }       
    }
}
