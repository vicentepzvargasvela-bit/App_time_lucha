using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_time_lucha_V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Boton_incio_Click_1(object sender, EventArgs e)
        {

            int minutos = Convert.ToInt32(Caja_min.Text);
            int segundos = Convert.ToInt32(Caja_seg.Text);

            while (minutos >= 0 && segundos >= 0)
            {

                Caja_min.Text = Convert.ToString(minutos);
                Caja_min.Text = minutos.ToString("00");
                Caja_seg.Text = Convert.ToString(segundos);
                Caja_seg.Text = segundos.ToString("00");
                Application.DoEvents();
                System.Threading.Thread.Sleep(1000);
                segundos--;
                this.BackColor = Color.ForestGreen;



                if (minutos == 0 && segundos == 0)
                {
                    this.BackColor = Color.Red;
                    break;
                }

                if (segundos < 0)
                {
                    
                    segundos = 59;
                    minutos--;
                }
            }

            MessageBox.Show("¡SE TERMINO EL TIEMPO !!!");

        }

        private void Form1_Load(object sender, EventArgs e)
        {  
        }

        private void Boton_pausa_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ALTO, TIEMPO FUERA...");
        }

        private void Boton_reinicio_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("SE REINICIARÁ EL CONTEO", "Confirmación", MessageBoxButtons.YesNo)== DialogResult.Yes)
            {
                
                Caja_min.Text = "00";
                Caja_seg.Text = "00";
            }

            

        }
    }

}