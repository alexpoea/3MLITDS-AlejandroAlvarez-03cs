using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLITDS_AlejandroAlvarez_03cs
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presiono el boton de limpiar");
            //txtCelsius.Text = "0.0";
            //txtFarenheit.Text = "0.0";
            //txtKelvin.Text = "0.0";
            txtCelsius.Clear();
            txtFarenheit.Clear();
            txtKelvin.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("presiono el boton de calcular");
            if ( txtCelsius.Text !="" || txtFarenheit.Text !=""||txtKelvin.Text!="")
            {
                //MessageBox.Show("celsius");
                if (!string.IsNullOrEmpty(txtCelsius.Text))
                {
                    MessageBox.Show("Celsius");
                    // obtenemos el valor del Texbos Celsius y se convierte de String a float
                    float ce = float.Parse(txtCelsius.Text);
                    float fa = (ce * 9.0f / 5.0f) + 32;
                    txtFarenheit.Text = fa.ToString();
                    float ke = ce + 273.15f;
                    txtKelvin.Text = ke.ToString();
                }
                else if(!string.IsNullOrEmpty(txtFarenheit.Text))
                {
                    MessageBox.Show("Farenheit");
                    float fa = float.Parse(txtFarenheit.Text);
                    float ce = (fa - 32) * 5.0f / 9.0f;
                    txtCelsius.Text = ce.ToString();
                    float ke = ce + 273.15f;
                    txtKelvin.Text = ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtKelvin.Text))
                {
                    MessageBox.Show("Kelvin");
                    float ke = float.Parse(txtKelvin.Text);
                    float ce = ke - 273.15f;
                    txtCelsius.Text = ce.ToString();
                    float fa = (ce * 9.0f / 5.0f) + 32;
                    txtFarenheit.Text = fa.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de la temperatura");
            }
        }
    }
}
