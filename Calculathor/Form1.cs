using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculathor
{
    
    public partial class Form1 : Form
    {   
        Double val = 0;
        string operatie = "";
        bool operatie_apasata = false, egal_apasat = false, radical_apasat = false ;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

        }

      
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           

        }
           
        private void button_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if ((calcul.Text == "0") || (operatie_apasata))
            {
                calcul.Text = string.Empty;
                rezultat.Text = string.Empty;
                rezultat.Text = "=";

            }
            operatie_apasata = false;

            if(egal_apasat)
            {
                calcul.Text = string.Empty;
                rezultat.Text = "=";
                salvat.Text = string.Empty;
            }
            egal_apasat = false;

            rezultat.Text = rezultat.Text + b.Text;
            calcul.Text = calcul.Text + b.Text;
           
        }

        private void button23_Click(object sender, EventArgs e)
        {
            calcul.Text = "0";
            rezultat.Text = "=0";
            salvat.Text = string.Empty;
            egal_apasat = false;
        }

        private void operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            egal_apasat = false;
            operatie = b.Text;
            string valoare = rezultat.Text;
            valoare = valoare.Substring(1);
            val = Double.Parse(valoare);
            operatie_apasata = true;
            if(operatie == "x^y")
                salvat.Text = valoare + " ^";
            else
                salvat.Text = valoare + " " + operatie;
            calcul.Text = string.Empty;


        }

        private void button16_Click(object sender, EventArgs e)
        {
            egal_apasat = true;
            operatie_apasata = false;
            salvat.Text = salvat.Text + " " + calcul.Text;
            try
            {
                switch (operatie)
                {
                    case "+":
                        rezultat.Text = "=" + (val + Double.Parse(calcul.Text)).ToString();
                        break;
                    case "-":
                        rezultat.Text = "=" + (val - Double.Parse(calcul.Text)).ToString();
                        break;
                    case "x":
                        rezultat.Text = "=" + (val * Double.Parse(calcul.Text)).ToString();
                        break;
                    case "÷":
                        rezultat.Text = "=" + (val / Double.Parse(calcul.Text)).ToString();
                        break;
                    case "x^y":
                        rezultat.Text = "=" + (Math.Pow(val, Double.Parse(calcul.Text))).ToString();
                        break;
                    default:
                        break;
                }
                if (radical_apasat)
                {
                    rezultat.Text = "=" + (Math.Sqrt(double.Parse(calcul.Text))).ToString();
                    radical_apasat = false;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("!!!\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
            calcul.Text = string.Empty; 


        }
        private void button20_Click(object sender, EventArgs e)
        {
            egal_apasat = false;
            calcul.Text = "2,7182818284";
            rezultat.Text = "=2,7182818284";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            egal_apasat = false;
            calcul.Text = "3,14159265359";
            rezultat.Text = "=3,14159265359";
        }

        private void button24_Click(object sender, EventArgs e)
        {
            calcul.Text = "0";
            rezultat.Text = "=";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            egal_apasat = false;
            radical_apasat = true;
            calcul.Text = "0";
            rezultat.Text = "=0";
            salvat.Text = "√";
            
        }

        private void button19_Click(object sender, EventArgs e)
        {   try
            {
                string valoare = rezultat.Text;
                valoare = valoare.Substring(1);
                int val = int.Parse(valoare);
                int d = val;
                bool ok = true;
                double rez = 1;
                if (ok)
                {
                    while ((d > 1))
                    {
                        rez = rez * d;
                        d = d - 1;
                    }
                    rezultat.Text = "=" + rez.ToString();
                    calcul.Text = string.Empty;
                    salvat.Text = val.ToString() + "!";
                    operatie_apasata = true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Nu este numar natural!\n", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
}
