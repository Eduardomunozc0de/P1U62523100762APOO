namespace Notas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            versionToolStripMenuItem = new ToolStripMenuItem();
            fuenteToolStripMenuItem = new ToolStripMenuItem();
            timesToolStripMenuItem = new ToolStripMenuItem();
            arialToolStripMenuItem = new ToolStripMenuItem();
            consolaToolStripMenuItem = new ToolStripMenuItem();
            tamañoToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            nToolStripMenuItem = new ToolStripMenuItem();
            logrosToolStripMenuItem = new ToolStripMenuItem();
            guardianDelMundoToolStripMenuItem = new ToolStripMenuItem();
            guardaTuPrimeraNotaToolStripMenuItem = new ToolStripMenuItem();
            primerTextoToolStripMenuItem = new ToolStripMenuItem();
            escribePorPrimeraVezToolStripMenuItem = new ToolStripMenuItem();
            escritorLegendarioToolStripMenuItem = new ToolStripMenuItem();
            escribe100CaracteresToolStripMenuItem = new ToolStripMenuItem();
            comoLlegamosHastaAquiToolStripMenuItem = new ToolStripMenuItem();
            escribe1000CaracteresToolStripMenuItem = new ToolStripMenuItem();
            estoRecienComienzaToolStripMenuItem = new ToolStripMenuItem();
            pasa5MinutosEscribiendoToolStripMenuItem = new ToolStripMenuItem();
            TXTNota = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            LBLCaracteres = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblTiempo = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Chartreuse;
            menuStrip1.BackgroundImage = (Image)resources.GetObject("menuStrip1.BackgroundImage");
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, ayudaToolStripMenuItem, fuenteToolStripMenuItem, tamañoToolStripMenuItem, nToolStripMenuItem, logrosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(843, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.BackColor = Color.LightGreen;
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoToolStripMenuItem, guardarToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            archivoToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 0);
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(92, 29);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.BackColor = Color.White;
            nuevoToolStripMenuItem.Image = (Image)resources.GetObject("nuevoToolStripMenuItem.Image");
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(167, 30);
            nuevoToolStripMenuItem.Text = "Abrir";
            nuevoToolStripMenuItem.Click += nuevoToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem
            // 
            guardarToolStripMenuItem.BackColor = Color.White;
            guardarToolStripMenuItem.Image = (Image)resources.GetObject("guardarToolStripMenuItem.Image");
            guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            guardarToolStripMenuItem.Size = new Size(167, 30);
            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += guardarToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.BackColor = Color.White;
            salirToolStripMenuItem.Image = Properties.Resources.nether;
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(167, 30);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.BackColor = Color.LightGreen;
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { versionToolStripMenuItem });
            ayudaToolStripMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ayudaToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 0);
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(81, 29);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // versionToolStripMenuItem
            // 
            versionToolStripMenuItem.BackColor = Color.White;
            versionToolStripMenuItem.Image = Properties.Resources.libro_y_pluma;
            versionToolStripMenuItem.Name = "versionToolStripMenuItem";
            versionToolStripMenuItem.Size = new Size(161, 30);
            versionToolStripMenuItem.Text = "Version";
            versionToolStripMenuItem.Click += versionToolStripMenuItem_Click;
            // 
            // fuenteToolStripMenuItem
            // 
            fuenteToolStripMenuItem.BackColor = Color.LightGreen;
            fuenteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { timesToolStripMenuItem, arialToolStripMenuItem, consolaToolStripMenuItem });
            fuenteToolStripMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fuenteToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 0);
            fuenteToolStripMenuItem.Name = "fuenteToolStripMenuItem";
            fuenteToolStripMenuItem.Size = new Size(84, 29);
            fuenteToolStripMenuItem.Text = "Fuente";
            // 
            // timesToolStripMenuItem
            // 
            timesToolStripMenuItem.Image = Properties.Resources.libroenchanted;
            timesToolStripMenuItem.Name = "timesToolStripMenuItem";
            timesToolStripMenuItem.Size = new Size(256, 30);
            timesToolStripMenuItem.Text = "Times New Roman";
            timesToolStripMenuItem.Click += timesToolStripMenuItem_Click;
            // 
            // arialToolStripMenuItem
            // 
            arialToolStripMenuItem.Image = Properties.Resources.libroenchanted;
            arialToolStripMenuItem.Name = "arialToolStripMenuItem";
            arialToolStripMenuItem.Size = new Size(256, 30);
            arialToolStripMenuItem.Text = "Arial";
            arialToolStripMenuItem.Click += arialToolStripMenuItem_Click;
            // 
            // consolaToolStripMenuItem
            // 
            consolaToolStripMenuItem.Image = Properties.Resources.libroenchanted;
            consolaToolStripMenuItem.Name = "consolaToolStripMenuItem";
            consolaToolStripMenuItem.Size = new Size(256, 30);
            consolaToolStripMenuItem.Text = "Consolas";
            consolaToolStripMenuItem.Click += consolaToolStripMenuItem_Click;
            // 
            // tamañoToolStripMenuItem
            // 
            tamañoToolStripMenuItem.BackColor = Color.LightGreen;
            tamañoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6, toolStripMenuItem7, toolStripMenuItem8 });
            tamañoToolStripMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tamañoToolStripMenuItem.ForeColor = Color.FromArgb(0, 64, 0);
            tamañoToolStripMenuItem.Name = "tamañoToolStripMenuItem";
            tamañoToolStripMenuItem.Size = new Size(93, 29);
            tamañoToolStripMenuItem.Text = "Tamaño";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Image = Properties.Resources.wood;
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(224, 30);
            toolStripMenuItem2.Text = "10";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Image = Properties.Resources.stone;
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(224, 30);
            toolStripMenuItem3.Text = "12";
            toolStripMenuItem3.Click += toolStripMenuItem3_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Image = Properties.Resources.golden;
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(224, 30);
            toolStripMenuItem4.Text = "16";
            toolStripMenuItem4.Click += toolStripMenuItem4_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Image = Properties.Resources.copper;
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(224, 30);
            toolStripMenuItem5.Text = "20";
            toolStripMenuItem5.Click += toolStripMenuItem5_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Image = Properties.Resources.iron;
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(224, 30);
            toolStripMenuItem6.Text = "28";
            toolStripMenuItem6.Click += toolStripMenuItem6_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Image = Properties.Resources.diamond;
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(224, 30);
            toolStripMenuItem7.Text = "32";
            toolStripMenuItem7.Click += toolStripMenuItem7_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Image = Properties.Resources.netherite;
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(224, 30);
            toolStripMenuItem8.Text = "64";
            toolStripMenuItem8.Click += toolStripMenuItem8_Click;
            // 
            // nToolStripMenuItem
            // 
            nToolStripMenuItem.BackColor = Color.LightGreen;
            nToolStripMenuItem.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nToolStripMenuItem.Name = "nToolStripMenuItem";
            nToolStripMenuItem.Size = new Size(35, 29);
            nToolStripMenuItem.Text = "N";
            nToolStripMenuItem.Click += nToolStripMenuItem_Click;
            // 
            // logrosToolStripMenuItem
            // 
            logrosToolStripMenuItem.BackColor = Color.LightGreen;
            logrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guardianDelMundoToolStripMenuItem, primerTextoToolStripMenuItem, escritorLegendarioToolStripMenuItem, comoLlegamosHastaAquiToolStripMenuItem, estoRecienComienzaToolStripMenuItem });
            logrosToolStripMenuItem.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logrosToolStripMenuItem.Name = "logrosToolStripMenuItem";
            logrosToolStripMenuItem.Size = new Size(83, 29);
            logrosToolStripMenuItem.Text = "Logros";
            // 
            // guardianDelMundoToolStripMenuItem
            // 
            guardianDelMundoToolStripMenuItem.BackColor = SystemColors.ControlDark;
            guardianDelMundoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guardaTuPrimeraNotaToolStripMenuItem });
            guardianDelMundoToolStripMenuItem.Image = (Image)resources.GetObject("guardianDelMundoToolStripMenuItem.Image");
            guardianDelMundoToolStripMenuItem.Name = "guardianDelMundoToolStripMenuItem";
            guardianDelMundoToolStripMenuItem.Size = new Size(329, 30);
            guardianDelMundoToolStripMenuItem.Text = "Guardian del Mundo ";
            guardianDelMundoToolStripMenuItem.Click += guardianDelMundoToolStripMenuItem_Click;
            // 
            // guardaTuPrimeraNotaToolStripMenuItem
            // 
            guardaTuPrimeraNotaToolStripMenuItem.Name = "guardaTuPrimeraNotaToolStripMenuItem";
            guardaTuPrimeraNotaToolStripMenuItem.Size = new Size(298, 30);
            guardaTuPrimeraNotaToolStripMenuItem.Text = "Guarda tu primera nota";
            // 
            // primerTextoToolStripMenuItem
            // 
            primerTextoToolStripMenuItem.BackColor = SystemColors.ControlDark;
            primerTextoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { escribePorPrimeraVezToolStripMenuItem });
            primerTextoToolStripMenuItem.Image = (Image)resources.GetObject("primerTextoToolStripMenuItem.Image");
            primerTextoToolStripMenuItem.Name = "primerTextoToolStripMenuItem";
            primerTextoToolStripMenuItem.Size = new Size(329, 30);
            primerTextoToolStripMenuItem.Text = "Primer Texto";
            // 
            // escribePorPrimeraVezToolStripMenuItem
            // 
            escribePorPrimeraVezToolStripMenuItem.Name = "escribePorPrimeraVezToolStripMenuItem";
            escribePorPrimeraVezToolStripMenuItem.Size = new Size(297, 30);
            escribePorPrimeraVezToolStripMenuItem.Text = "Escribe por primera vez";
            // 
            // escritorLegendarioToolStripMenuItem
            // 
            escritorLegendarioToolStripMenuItem.BackColor = SystemColors.ControlDark;
            escritorLegendarioToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { escribe100CaracteresToolStripMenuItem });
            escritorLegendarioToolStripMenuItem.Image = Properties.Resources.libro_n;
            escritorLegendarioToolStripMenuItem.Name = "escritorLegendarioToolStripMenuItem";
            escritorLegendarioToolStripMenuItem.Size = new Size(329, 30);
            escritorLegendarioToolStripMenuItem.Text = "Escritor Legendario";
            // 
            // escribe100CaracteresToolStripMenuItem
            // 
            escribe100CaracteresToolStripMenuItem.Name = "escribe100CaracteresToolStripMenuItem";
            escribe100CaracteresToolStripMenuItem.Size = new Size(285, 30);
            escribe100CaracteresToolStripMenuItem.Text = "Escribe 100 caracteres";
            // 
            // comoLlegamosHastaAquiToolStripMenuItem
            // 
            comoLlegamosHastaAquiToolStripMenuItem.BackColor = SystemColors.ControlDark;
            comoLlegamosHastaAquiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { escribe1000CaracteresToolStripMenuItem });
            comoLlegamosHastaAquiToolStripMenuItem.Image = Properties.Resources.librooo;
            comoLlegamosHastaAquiToolStripMenuItem.Name = "comoLlegamosHastaAquiToolStripMenuItem";
            comoLlegamosHastaAquiToolStripMenuItem.Size = new Size(329, 30);
            comoLlegamosHastaAquiToolStripMenuItem.Text = "Como llegamos hasta aqui?";
            // 
            // escribe1000CaracteresToolStripMenuItem
            // 
            escribe1000CaracteresToolStripMenuItem.Name = "escribe1000CaracteresToolStripMenuItem";
            escribe1000CaracteresToolStripMenuItem.Size = new Size(306, 30);
            escribe1000CaracteresToolStripMenuItem.Text = "Escribe 1,000 caracteres!";
            // 
            // estoRecienComienzaToolStripMenuItem
            // 
            estoRecienComienzaToolStripMenuItem.BackColor = SystemColors.ControlDark;
            estoRecienComienzaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pasa5MinutosEscribiendoToolStripMenuItem });
            estoRecienComienzaToolStripMenuItem.Image = Properties.Resources.reloj;
            estoRecienComienzaToolStripMenuItem.Name = "estoRecienComienzaToolStripMenuItem";
            estoRecienComienzaToolStripMenuItem.Size = new Size(329, 30);
            estoRecienComienzaToolStripMenuItem.Text = "Esto recien comienza";
            // 
            // pasa5MinutosEscribiendoToolStripMenuItem
            // 
            pasa5MinutosEscribiendoToolStripMenuItem.Name = "pasa5MinutosEscribiendoToolStripMenuItem";
            pasa5MinutosEscribiendoToolStripMenuItem.Size = new Size(329, 30);
            pasa5MinutosEscribiendoToolStripMenuItem.Text = "Pasa 5 minutos escribiendo";
            // 
            // TXTNota
            // 
            TXTNota.Location = new Point(31, 47);
            TXTNota.Multiline = true;
            TXTNota.Name = "TXTNota";
            TXTNota.Size = new Size(776, 407);
            TXTNota.TabIndex = 1;
            TXTNota.TextChanged += TXTNota_TextChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // statusStrip1
            // 
            statusStrip1.BackgroundImage = Properties.Resources.piedra;
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, LBLCaracteres, toolStripStatusLabel2, lblTiempo });
            statusStrip1.Location = new Point(0, 472);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(843, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(86, 20);
            toolStripStatusLabel1.Text = "Caracteres:";
            // 
            // LBLCaracteres
            // 
            LBLCaracteres.Name = "LBLCaracteres";
            LBLCaracteres.Size = new Size(0, 20);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(152, 20);
            toolStripStatusLabel2.Text = "Tiempo de Escritura:";
            // 
            // lblTiempo
            // 
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(0, 20);
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(843, 498);
            Controls.Add(statusStrip1);
            Controls.Add(TXTNota);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Notas Craft";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private TextBox TXTNota;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolStripMenuItem fuenteToolStripMenuItem;
        private ToolStripMenuItem tamañoToolStripMenuItem;
        private ToolStripMenuItem timesToolStripMenuItem;
        private ToolStripMenuItem arialToolStripMenuItem;
        private ToolStripMenuItem consolaToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem nToolStripMenuItem;
        private ToolStripMenuItem versionToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem8;
        private ToolStripMenuItem logrosToolStripMenuItem;
        private ToolStripMenuItem guardianDelMundoToolStripMenuItem;
        private ToolStripMenuItem primerTextoToolStripMenuItem;
        private ToolStripMenuItem escritorLegendarioToolStripMenuItem;
        private ToolStripMenuItem comoLlegamosHastaAquiToolStripMenuItem;
        private ToolStripMenuItem guardaTuPrimeraNotaToolStripMenuItem;
        private ToolStripMenuItem escribePorPrimeraVezToolStripMenuItem;
        private ToolStripMenuItem escribe100CaracteresToolStripMenuItem;
        private ToolStripMenuItem escribe1000CaracteresToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel LBLCaracteres;
        private System.Windows.Forms.Timer timer1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblTiempo;
        private ToolStripMenuItem estoRecienComienzaToolStripMenuItem;
        private ToolStripMenuItem pasa5MinutosEscribiendoToolStripMenuItem;
    }
}
