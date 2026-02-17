namespace calculadora1
{
    public partial class Form1 : Form
    {
        Calculadora miCalcu=new Calculadora();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "+";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "-";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "X";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label1.Text = "/";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "") || (textBox2.Text == ""))
            {
                MessageBox.Show("Rellene los campos");
            }
            else
            {
                double n1 = Convert.ToDouble(textBox1.Text);
                double n2 = Convert.ToDouble(textBox2.Text);
                if (label1.Text == "+")
                {
                    double r = miCalcu.sumar(n1, n2);
                    textBox3.Text = r.ToString();
                }
                else if (label1.Text == "-")
                {
                    double r = miCalcu.restar(n1, n2);
                    textBox3.Text = r.ToString();
                }
                else if (label1.Text == "X")
                {
                    double r = miCalcu.multiplicar(n1, n2);
                    textBox3.Text = r.ToString();
                }
                else if (label1.Text == "/")
                {
                    if (n2 == 0) { MessageBox.Show("El segundo valor no puede ser cero"); }
                    else
                    {
                        double r = miCalcu.dividir(n1, n2);
                        textBox3.Text = r.ToString();
                    }
                }
                else if (label1.Text == "?")
                {
                    MessageBox.Show("Seleccione una operación");
                }
            }
        }
    }
}