namespace Reproductor_musica
{
    partial class Music
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Music));
            this.barra_control = new XComponent.SliderBar.MACTrackBar();
            this.nombre_cancion = new System.Windows.Forms.TextBox();
            this.btn_Play = new System.Windows.Forms.Button();
            this.btn_cerrar = new System.Windows.Forms.Button();
            this.btn_minimizar = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_atrasar = new System.Windows.Forms.Button();
            this.btn_adelantar = new System.Windows.Forms.Button();
            this.lbl_tiempo1 = new System.Windows.Forms.TextBox();
            this.lbl_tiempo2 = new System.Windows.Forms.TextBox();
            this.MediaPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.btn_añadir = new System.Windows.Forms.Button();
            this.GIF_cancion = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Lista_De_Reproduccion = new System.Windows.Forms.ListBox();
            this.panel_mover = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.MediaPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GIF_cancion)).BeginInit();
            this.SuspendLayout();
            // 
            // barra_control
            // 
            this.barra_control.BackColor = System.Drawing.Color.Transparent;
            this.barra_control.BorderColor = System.Drawing.SystemColors.ActiveBorder;
            this.barra_control.Enabled = false;
            this.barra_control.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barra_control.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(125)))), ((int)(((byte)(123)))));
            this.barra_control.IndentHeight = 6;
            this.barra_control.Location = new System.Drawing.Point(42, 415);
            this.barra_control.Maximum = 10;
            this.barra_control.Minimum = 0;
            this.barra_control.Name = "barra_control";
            this.barra_control.Size = new System.Drawing.Size(387, 28);
            this.barra_control.TabIndex = 0;
            this.barra_control.TextTickStyle = System.Windows.Forms.TickStyle.None;
            this.barra_control.TickColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(146)))), ((int)(((byte)(148)))));
            this.barra_control.TickHeight = 4;
            this.barra_control.TickStyle = System.Windows.Forms.TickStyle.None;
            this.barra_control.TrackerColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(139)))), ((int)(((byte)(250)))));
            this.barra_control.TrackerSize = new System.Drawing.Size(16, 16);
            this.barra_control.TrackLineColor = System.Drawing.Color.White;
            this.barra_control.TrackLineHeight = 3;
            this.barra_control.TrackLineSelectedColor = System.Drawing.Color.DimGray;
            this.barra_control.Value = 0;
            this.barra_control.ValueChanged += new XComponent.SliderBar.ValueChangedHandler(this.barra_control_ValueChanged);
            // 
            // nombre_cancion
            // 
            this.nombre_cancion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.nombre_cancion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nombre_cancion.Font = new System.Drawing.Font("Bookman Old Style", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombre_cancion.ForeColor = System.Drawing.Color.White;
            this.nombre_cancion.Location = new System.Drawing.Point(42, 359);
            this.nombre_cancion.Multiline = true;
            this.nombre_cancion.Name = "nombre_cancion";
            this.nombre_cancion.Size = new System.Drawing.Size(387, 50);
            this.nombre_cancion.TabIndex = 1;
            this.nombre_cancion.Text = "🀰";
            this.nombre_cancion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Play
            // 
            this.btn_Play.FlatAppearance.BorderSize = 0;
            this.btn_Play.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Play.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Play.ForeColor = System.Drawing.Color.White;
            this.btn_Play.Location = new System.Drawing.Point(243, 462);
            this.btn_Play.Name = "btn_Play";
            this.btn_Play.Size = new System.Drawing.Size(38, 60);
            this.btn_Play.TabIndex = 2;
            this.btn_Play.Text = "▶";
            this.btn_Play.UseVisualStyleBackColor = true;
            this.btn_Play.Click += new System.EventHandler(this.btn_Play_Click);
            // 
            // btn_cerrar
            // 
            this.btn_cerrar.FlatAppearance.BorderSize = 0;
            this.btn_cerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cerrar.ForeColor = System.Drawing.Color.White;
            this.btn_cerrar.Location = new System.Drawing.Point(675, 12);
            this.btn_cerrar.Name = "btn_cerrar";
            this.btn_cerrar.Size = new System.Drawing.Size(27, 28);
            this.btn_cerrar.TabIndex = 3;
            this.btn_cerrar.Text = "X";
            this.btn_cerrar.UseVisualStyleBackColor = true;
            this.btn_cerrar.Click += new System.EventHandler(this.btn_cerrar_Click);
            // 
            // btn_minimizar
            // 
            this.btn_minimizar.FlatAppearance.BorderSize = 0;
            this.btn_minimizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_minimizar.ForeColor = System.Drawing.Color.White;
            this.btn_minimizar.Location = new System.Drawing.Point(638, 12);
            this.btn_minimizar.Name = "btn_minimizar";
            this.btn_minimizar.Size = new System.Drawing.Size(27, 28);
            this.btn_minimizar.TabIndex = 4;
            this.btn_minimizar.Text = "一";
            this.btn_minimizar.UseVisualStyleBackColor = true;
            this.btn_minimizar.Click += new System.EventHandler(this.btn_minimizar_Click);
            // 
            // btn_Stop
            // 
            this.btn_Stop.FlatAppearance.BorderSize = 0;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.Location = new System.Drawing.Point(199, 462);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(38, 60);
            this.btn_Stop.TabIndex = 5;
            this.btn_Stop.Text = "⏸";
            this.btn_Stop.UseVisualStyleBackColor = true;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_atrasar
            // 
            this.btn_atrasar.FlatAppearance.BorderSize = 0;
            this.btn_atrasar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_atrasar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_atrasar.ForeColor = System.Drawing.Color.White;
            this.btn_atrasar.Location = new System.Drawing.Point(155, 462);
            this.btn_atrasar.Name = "btn_atrasar";
            this.btn_atrasar.Size = new System.Drawing.Size(38, 60);
            this.btn_atrasar.TabIndex = 6;
            this.btn_atrasar.Text = "⏮";
            this.btn_atrasar.UseVisualStyleBackColor = true;
            this.btn_atrasar.Click += new System.EventHandler(this.btn_atrasar_Click);
            // 
            // btn_adelantar
            // 
            this.btn_adelantar.FlatAppearance.BorderSize = 0;
            this.btn_adelantar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_adelantar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_adelantar.ForeColor = System.Drawing.Color.White;
            this.btn_adelantar.Location = new System.Drawing.Point(287, 462);
            this.btn_adelantar.Name = "btn_adelantar";
            this.btn_adelantar.Size = new System.Drawing.Size(38, 60);
            this.btn_adelantar.TabIndex = 7;
            this.btn_adelantar.Text = "⏭";
            this.btn_adelantar.UseVisualStyleBackColor = true;
            this.btn_adelantar.Click += new System.EventHandler(this.btn_adelantar_Click);
            // 
            // lbl_tiempo1
            // 
            this.lbl_tiempo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.lbl_tiempo1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbl_tiempo1.Font = new System.Drawing.Font("Bookman Old Style", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tiempo1.ForeColor = System.Drawing.Color.White;
            this.lbl_tiempo1.Location = new System.Drawing.Point(42, 449);
            this.lbl_tiempo1.Name = "lbl_tiempo1";
            this.lbl_tiempo1.Size = new System.Drawing.Size(53, 16);
            this.lbl_tiempo1.TabIndex = 8;
            this.lbl_tiempo1.Text = "\r\n✩";
            // 
            // lbl_tiempo2
            // 
            this.lbl_tiempo2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.lbl_tiempo2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbl_tiempo2.Font = new System.Drawing.Font("Bookman Old Style", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tiempo2.ForeColor = System.Drawing.Color.White;
            this.lbl_tiempo2.Location = new System.Drawing.Point(385, 449);
            this.lbl_tiempo2.Name = "lbl_tiempo2";
            this.lbl_tiempo2.Size = new System.Drawing.Size(44, 16);
            this.lbl_tiempo2.TabIndex = 9;
            this.lbl_tiempo2.Text = "\r\n✩";
            // 
            // MediaPlayer
            // 
            this.MediaPlayer.Enabled = true;
            this.MediaPlayer.Location = new System.Drawing.Point(692, 527);
            this.MediaPlayer.Name = "MediaPlayer";
            this.MediaPlayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("MediaPlayer.OcxState")));
            this.MediaPlayer.Size = new System.Drawing.Size(10, 10);
            this.MediaPlayer.TabIndex = 11;
            // 
            // btn_añadir
            // 
            this.btn_añadir.FlatAppearance.BorderSize = 0;
            this.btn_añadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_añadir.ForeColor = System.Drawing.Color.White;
            this.btn_añadir.Location = new System.Drawing.Point(12, 12);
            this.btn_añadir.Name = "btn_añadir";
            this.btn_añadir.Size = new System.Drawing.Size(23, 28);
            this.btn_añadir.TabIndex = 12;
            this.btn_añadir.Text = "▤";
            this.btn_añadir.UseVisualStyleBackColor = true;
            this.btn_añadir.Click += new System.EventHandler(this.btn_añadir_Click);
            // 
            // GIF_cancion
            // 
            this.GIF_cancion.ErrorImage = null;
            this.GIF_cancion.Image = ((System.Drawing.Image)(resources.GetObject("GIF_cancion.Image")));
            this.GIF_cancion.InitialImage = null;
            this.GIF_cancion.Location = new System.Drawing.Point(77, 48);
            this.GIF_cancion.Name = "GIF_cancion";
            this.GIF_cancion.Size = new System.Drawing.Size(330, 288);
            this.GIF_cancion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.GIF_cancion.TabIndex = 10;
            this.GIF_cancion.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Lista_De_Reproduccion
            // 
            this.Lista_De_Reproduccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.Lista_De_Reproduccion.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lista_De_Reproduccion.ForeColor = System.Drawing.Color.White;
            this.Lista_De_Reproduccion.FormattingEnabled = true;
            this.Lista_De_Reproduccion.ItemHeight = 22;
            this.Lista_De_Reproduccion.Location = new System.Drawing.Point(447, 98);
            this.Lista_De_Reproduccion.Name = "Lista_De_Reproduccion";
            this.Lista_De_Reproduccion.Size = new System.Drawing.Size(236, 312);
            this.Lista_De_Reproduccion.TabIndex = 14;
            this.Lista_De_Reproduccion.SelectedIndexChanged += new System.EventHandler(this.Lista_De_Reproduccion_SelectedIndexChanged);
            // 
            // panel_mover
            // 
            this.panel_mover.Location = new System.Drawing.Point(12, 12);
            this.panel_mover.Name = "panel_mover";
            this.panel_mover.Size = new System.Drawing.Size(698, 30);
            this.panel_mover.TabIndex = 16;
            this.panel_mover.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel_mover_MouseMove);
            // 
            // Music
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(714, 549);
            this.ControlBox = false;
            this.Controls.Add(this.Lista_De_Reproduccion);
            this.Controls.Add(this.btn_añadir);
            this.Controls.Add(this.MediaPlayer);
            this.Controls.Add(this.GIF_cancion);
            this.Controls.Add(this.lbl_tiempo2);
            this.Controls.Add(this.lbl_tiempo1);
            this.Controls.Add(this.btn_adelantar);
            this.Controls.Add(this.btn_atrasar);
            this.Controls.Add(this.btn_Stop);
            this.Controls.Add(this.btn_minimizar);
            this.Controls.Add(this.btn_cerrar);
            this.Controls.Add(this.btn_Play);
            this.Controls.Add(this.nombre_cancion);
            this.Controls.Add(this.barra_control);
            this.Controls.Add(this.panel_mover);
            this.Font = new System.Drawing.Font("Segoe UI Semilight", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Music";
            ((System.ComponentModel.ISupportInitialize)(this.MediaPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GIF_cancion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private XComponent.SliderBar.MACTrackBar barra_control;
        private System.Windows.Forms.TextBox nombre_cancion;
        private System.Windows.Forms.Button btn_Play;
        private System.Windows.Forms.Button btn_cerrar;
        private System.Windows.Forms.Button btn_minimizar;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Button btn_atrasar;
        private System.Windows.Forms.Button btn_adelantar;
        private System.Windows.Forms.TextBox lbl_tiempo1;
        private System.Windows.Forms.TextBox lbl_tiempo2;
        private System.Windows.Forms.PictureBox GIF_cancion;
        private AxWMPLib.AxWindowsMediaPlayer MediaPlayer;
        private System.Windows.Forms.Button btn_añadir;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ListBox Lista_De_Reproduccion;
        private System.Windows.Forms.Panel panel_mover;
    }
}

