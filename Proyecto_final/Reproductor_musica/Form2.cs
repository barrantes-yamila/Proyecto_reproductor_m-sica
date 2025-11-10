using Detallitos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reproductor_musica
{
    public partial class incio_usuarios : Form
    {
        public static class DatosGlobales
        {
            public static Arbolito arbolUsuarios = new Arbolito();
            public static int contadorID = 1;
            public static string UsuarioActual = null;
        }
        Arbolito users = new Arbolito();
        int contadorID = 1;
        public incio_usuarios()
        {
            InitializeComponent();
        }     
        private void incio_usuarios_Load(object sender, EventArgs e)
        {

        }
        public void btn_inicio_Click(object sender, EventArgs e) //Registro de usuarios
        {
            var usuario = DatosGlobales.arbolUsuarios.BuscarPorNombre(DatosGlobales.arbolUsuarios.raiz_principal, txt_nombre.Text);
            if (usuario != null)
            {
                DatosGlobales.UsuarioActual = txt_nombre.Text;
                MessageBox.Show($"Bienvenido {DatosGlobales.UsuarioActual}!");
                Music formMusic = new Music();
                formMusic.Show();
            }
            else
            {
                MessageBox.Show("Usuario no encontrado. Regístrate primero.");
            }
        }

         private void txt_nombre_TextChanged(object sender, EventArgs e) 
        {
          char[] caracteres_no_permitidos = { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '-', 
                '+', '=', '{', '}', '[', ']', '|', '\\', ':', ';', '"', '\'', '<', '>', ',', '.', '?', 
                '/', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            foreach (char c in caracteres_no_permitidos)
            {
                if (txt_nombre.Text.Contains(c))
                {
                    MessageBox.Show("El nombre no puede contener caracteres especiales ni números.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_nombre.Text = txt_nombre.Text.Replace(c.ToString(), "");
                    txt_nombre.SelectionStart = txt_nombre.Text.Length; 
                }
            }
        }
        private void txt_contraseña_TextChanged(object sender, EventArgs e)
        {
            txt_contraseña.PasswordChar = '*';           
        }
        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CerrarSesion_bton_Click(object sender, EventArgs e)
        {
            DatosGlobales.UsuarioActual = null;
            txt_nombre.Clear();
            txt_contraseña.Clear();
            MessageBox.Show("Sesión cerrada con éxito.");
        }

        private void Btton_Registrar_Click(object sender, EventArgs e)
        {
            int id = DatosGlobales.contadorID;

            DatosGlobales.arbolUsuarios.Insertar(ref DatosGlobales.arbolUsuarios.raiz_principal, id, txt_nombre.Text);

            DatosGlobales.contadorID++;

            MessageBox.Show("Usuario registrado con ID: " + id, "Registro Exitoso", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_nombre.Clear();
            txt_contraseña.Clear(); 
        }

        private void ajustes_Click(object sender, EventArgs e)
        {
            Mostrar_usuarios formMostrarUsuarios = new Mostrar_usuarios();
            formMostrarUsuarios.Show();
            this.Hide();
        }
    }
}
