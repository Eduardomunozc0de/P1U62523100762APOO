namespace Notas
{
    public partial class Form1 : Form
    {
        bool logroPrimerTexto = false;
        bool logroGuardado = false;
        bool logro100Caracteres = false;
        bool logro1000Caracteres = false;
        bool logro5Minutos = false;

        int segundos = 0;
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Bienvenido a Notas-Craft");

            timer1.Interval = 1000;
            timer1.Start();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamReader leer = new StreamReader(openFileDialog1.FileName);
                TXTNota.Text = leer.ReadToEnd();
                leer.Close();
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1 == null)
            {
                saveFileDialog1 = new SaveFileDialog();
            }
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog1.FileName;
                FileStream archivo = new FileStream(path, FileMode.Create, FileAccess.Write);
                StreamWriter ArchivoEscribir = new StreamWriter(archivo);
                ArchivoEscribir.WriteLine(TXTNota.Text);
                ArchivoEscribir.Close();

                if (!logroGuardado)
                {
                    logroGuardado = true;

                    MessageBox.Show("¡Logro desbloqueado!\n\n" + "Guardian del Mundo\n" + "Guardaste tu primera nota.", "Logro Especial");

                    guardianDelMundoToolStripMenuItem.BackColor = Color.Gold;
                }
            }
            else
            {
                MessageBox.Show("Ningun archivo seleccionado");
            }
        }

        private void arialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font("Arial", TXTNota.Font.Size);
        }

        private void timesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font("Times New Roman", TXTNota.Font.Size);
        }

        private void consolaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font("Consolas", TXTNota.Font.Size);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 10);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 12);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 16);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 20);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 28);
        }

        private void nToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TXTNota.Font.Bold)
            {
                TXTNota.Font = new Font(TXTNota.Font, FontStyle.Regular);
            }
            else
            {
                TXTNota.Font = new Font(TXTNota.Font, FontStyle.Bold);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Desea salir de la APP?", "Notas-Craft", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 32);
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            TXTNota.Font = new Font(TXTNota.Font.FontFamily, 64);
        }

        private void versionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Notas-Craft \n\n" + "Version: 1.0\n\n" + "Funciones disponibles:\n" + "Guardar notas\n" + "Abrir archivos\n" + "Cambiar fuente\n" + "Modificar tamaño\n" + "Activar negritas\n\n" + "Sistema de logros\n\n" + "Desarrollado por:\n" + "Jesús Eduardo Muñoz Delgado\n\n" + "Construido con C# y Windows Forms.", "Acerca de Notas Craft");
        }

        private void TXTNota_TextChanged(object sender, EventArgs e)
        {
            LBLCaracteres.Text = "" + TXTNota.Text.Length;

            if (TXTNota.Text.Length > 0 && !logroPrimerTexto)
            {
                logroPrimerTexto = true;

                MessageBox.Show("¡Logro desbloqueado!\n\n" + "Primer Texto\n" + "Escribiste tu primera nota.", "Logro Comun");

                primerTextoToolStripMenuItem.BackColor = Color.Gold;
            }
            if (TXTNota.Text.Length >= 100 && !logro100Caracteres)
            {
                logro100Caracteres = true;

                MessageBox.Show("¡Logro desbloqueado!\n\n" + "Escritor Legendario\n" + "Escribiste mas de 100 caracteres.", "Logro Avanzado");

                escritorLegendarioToolStripMenuItem.BackColor = Color.Gold;
            }
            if (TXTNota.Text.Length >= 1000 && !logro1000Caracteres)
            {
                logro1000Caracteres = true;

                MessageBox.Show("¡Logro desbloqueado!\n\n" + "¿Cómo llegamos hasta aqui?\n" + "Escribiste más de 1000 caracteres.\n\n" + "Toca algo de pasto!", "LOGRO LEGENDARIO");

                comoLlegamosHastaAquiToolStripMenuItem.BackColor = Color.Gold;
            }
        }

        private void guardianDelMundoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            segundos++;

            TimeSpan tiempo = TimeSpan.FromSeconds(segundos);

            lblTiempo.Text = tiempo.ToString(@"mm\:ss");

            if (segundos >= 300 && !logro5Minutos)
            {
                logro5Minutos = true;

                MessageBox.Show("¡Logro desbloqueado!\n\n" +"Esto recien comienza\n" +"Pasaste 5 minutos escribiendo.","Logro Especial");

                estoRecienComienzaToolStripMenuItem.ForeColor = Color.Gold;
            }
        }
    }
}
