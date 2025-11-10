using Detallitos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Reproductor_musica
{
    public partial class Music : Form
    {
        public Music()
        {
            InitializeComponent();
        }
        private Lista_Circular_Doble playlist = new Lista_Circular_Doble();
        private Nodo cancionActual = null;
        private Cola colareproduccion = new Cola();

        private void btn_añadir_Click(object sender, EventArgs e)
        {
            OpenFileDialog p = new OpenFileDialog();
            p.Multiselect = true;
            p.Filter = "Audio|*.mp3;*.wav";

            if (p.ShowDialog() == DialogResult.OK)
            {
                foreach (string ruta in p.FileNames)
                {
                    string nombre = Path.GetFileNameWithoutExtension(ruta);
                    string artista = "";
                    Nodo cancion = new Nodo(nombre, artista, ruta);
                    playlist.Agregar(cancion);
                    //colareproduccion.Encolar(cancion);
                    Lista_De_Reproduccion.Items.Add(cancion);
                }
                if (!playlist.EstaVacia)
                {
                    ReproducirCancion(playlist.Actual());
                }
            }
        }
        public void ReproducirCancion(Nodo cancion)
        {
            if (cancion == null) return; 
            MediaPlayer.URL = cancion.Ruta;
            nombre_cancion.Text = cancion.ToString();
            GIF_cancion.Image = Reproductor_musica.Properties.Resources.imagen_gif;
            timer1.Start();
        }
        private void Abrir_musica (string ruta)
        {
            try
            {
                MediaPlayer.URL = ruta;
                GIF_cancion.Image = Reproductor_musica.Properties.Resources.imagen_gif;
                timer1.Start();
            } catch (Exception)
            {
                throw;
            }
        }
        private void btn_cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void Progreso_Actual ()
        {
            if (MediaPlayer.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                barra_control.Maximum = (int)MediaPlayer.Ctlcontrols.currentItem.duration;
                timer1.Start();
            }
            else if (MediaPlayer.playState == WMPLib.WMPPlayState.wmppsPaused)
            {
                timer1.Stop();
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Progreso_Actual();
            barra_control.Value = (int)MediaPlayer.Ctlcontrols.currentPosition;
            lbl_tiempo2.Text = MediaPlayer.currentMedia.durationString;
            lbl_tiempo1.Text = MediaPlayer.Ctlcontrols.currentPositionString;
        }
        private void barra_control_ValueChanged(object sender, decimal value)
        {
            if (barra_control.Value != (int)MediaPlayer.Ctlcontrols.currentPosition)
            {
                MediaPlayer.Ctlcontrols.currentPosition = barra_control.Value;
            }
        }
        private void btn_Play_Click(object sender, EventArgs e)
        {
            MediaPlayer.Ctlcontrols.play();
            timer1.Start();
            GIF_cancion.Image = Reproductor_musica.Properties.Resources.imagen_gif;
        }
        private void btn_Stop_Click(object sender, EventArgs e)
        {
            MediaPlayer.Ctlcontrols.stop();
            timer1.Stop();
            GIF_cancion.Image = Reproductor_musica.Properties.Resources.imagen1;
        }
        private void btn_adelantar_Click(object sender, EventArgs e)
        {
            Nodo siguiente = playlist.Siguiente();
            if (siguiente != null)
            {
                ReproducirCancion(siguiente);
            }
        }
        private void btn_atrasar_Click(object sender, EventArgs e)
        {
            Nodo anterior = playlist.Anterior();
            if (anterior != null)
            {
                ReproducirCancion(anterior);
            }
        }

        private void Lista_De_Reproduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ReproducirCancion(cancion);
            //MessageBox.Show(Lista_De_Reproduccion.SelectedIndex.ToString());
            int index = Lista_De_Reproduccion.SelectedIndex;

            Nodo actual = playlist.primero;
            for (int i = 0; i < index; i++)
            {
                if (actual != null)
                {
                    actual = actual.Siguiente;
                }
            }
            ReproducirCancion(actual);
        }

        private void btn_minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        int posy = 0;
        int posx = 0;
        private void panel_mover_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                posx = e.X;
                posy = e.Y;
            }
            else
            {
                Left = Left + (e.X - posx);
                Top = Top + (e.Y - posy);
            }
        }
    }
}
