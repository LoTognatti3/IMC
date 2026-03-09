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

namespace esIMC_Tognetti
{
    public struct Informazioni
    {
        public string cono;
        public float imc;
        public Informazioni(string c, float i)
        {
            cono = c;
            imc = i;
        }
    }
        public partial class Form1 : Form
    {
        List<Informazioni> listaIMC = new List<Informazioni>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btn_esegui_Click(object sender, EventArgs e)
        {
            if (rdb_singolo.Checked)
            {
                string nome = txt_nome.Text;
                float peso = float.Parse(txt_peso.Text);
                float altezza = float.Parse(txt_altezza.Text);
                float IMC = 0;
                altezza /= 100;
                IMC = peso / (altezza * altezza);
                Informazioni info = new Informazioni(nome, IMC);
                listaIMC.Add(info);
                lst_IMC.Items.Add($"{info.cono} il tuo IMC è {info.imc}");
            }
            if (rdb_media.Checked)
            {
                float somma = 0;
                int plus = 0;
                if (listaIMC.Count == 0)
                {
                    MessageBox.Show("Non ci sono IMC da calcolare.");
                    return;
                }
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    somma += listaIMC[i].imc;
                    plus++;
                }
                float media = somma / plus;
                MessageBox.Show($"La media degli IMC è {media}");
            }
            if (rdb_moda.Checked)
            {
                float max = 0;
                if (listaIMC.Count == 0)
                {
                    MessageBox.Show("Non ci sono IMC da analizzare.");
                    return;
                }
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    if (listaIMC[i].imc > max)
                    {
                        max = listaIMC[i].imc;
                    }
                }
                MessageBox.Show($"La moda degli IMC è {max}");
            }
            if (rdb_mediana.Checked)
            {
                float[] A = new float[listaIMC.Count];
                int plus = 1;
                float mediana1 = 0;
                float mediana2 = 0;
                float mediana;
                if (listaIMC.Count == 0)
                {
                    MessageBox.Show("Non ci sono IMC da calcolare.");
                    return;
                }
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    A[i] = listaIMC[i].imc;
                    plus++;
                }
                Array.Sort(A);
                if (plus % 2 == 0)
                {
                    mediana = A[plus / 2];
                    MessageBox.Show($"La mediana delle IMC è {mediana}");
                }
                else
                {
                    mediana1 = A[plus / 2];
                    mediana2 = A[plus / 2 - 1];
                    mediana = (mediana1 + mediana2) / 2;
                    MessageBox.Show($"La mediana delle IMC è {mediana}");
                }
            }
            if (rdb_varianza.Checked)
            {
                if (listaIMC.Count == 0)
                {
                    MessageBox.Show("Non ci sono IMC da calcolare.");
                    return;
                }
                float[] A = new float[listaIMC.Count];
                float[] B = new float[listaIMC.Count];
                float media, variabilita, somma, numero, plus;
                media = 0;
                variabilita = 0;
                somma = 0;
                plus = 0;
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    A[i] = listaIMC[i].imc;
                }
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    numero = A[i];
                    somma += numero;
                    plus++;
                }
                media = somma / plus;
                plus = 0;
                for (int i = 0; i < listaIMC.Count; i++)
                {
                    B[i] = (float)(Math.Sqrt(A[i] - media));
                    variabilita += B[i];
                    plus++;
                }
                MessageBox.Show($"la variaabilità tra gli IMC è {variabilita}");
            }
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {

        }
        private void txt_nome_TextChanged_KeyPress(object sender, KeyPressEventArgs e)
        {
            char carattere = e.KeyChar;
            if(!char.IsLetter(carattere) && !char.IsControl(carattere) && carattere != '\n' && carattere != '\r')
            {
                e.Handled = true;
            }
        }

        private void txt_peso_TextChanged(object sender, EventArgs e)
        {

        }
        private void txt_peso_TextChanged_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numero = e.KeyChar;
            if(!char.IsNumber(numero) && !char.IsControl(numero))
            {
                e.Handled = true;
            }
        }

        private void txt_altezza_TextChanged(object sender, EventArgs e)
        {

        }
        private void txt_altezza_TextChanged_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numero = e.KeyChar;
            if (!char.IsNumber(numero) && !char.IsControl(numero) && numero != '.')
            {
                e.Handled = true;
            }
        }

        private void btn_salva_Click(object sender, EventArgs e)
        {
            StreamWriter writer = new StreamWriter("file.txt", false);
            for (int i = 0; i < listaIMC.Count; i++)
            {
                writer.WriteLine($"{listaIMC[i].cono} {listaIMC[i].imc} \n\r");
            }
            writer.Close();
        }

        private void btn_avvia_Click(object sender, EventArgs e)
        {
            pnl_copertura.Visible = false;
            btn_avvia.Enabled = false;
            btn_avvia.Visible = false;
        }
    }
}
