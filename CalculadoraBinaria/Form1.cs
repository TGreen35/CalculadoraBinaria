namespace CalculadoraBinaria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }
        public int claseNum()
        {
            string ente = entrada.Text;
            string clase = ente.Split('.')[0];
            int Num = int.Parse(clase);
            return Num;
        }

        private void total_Click(object sender, EventArgs e)
        {
            double a = 128;
            double b = 64;
            double c = 32;
            double d = 16;
            double es = 8;
            double f = 4;
            double g = 2;
            double h = 1;
            double op = 0;
            const int x = 1;
            const int y = 0;


            if (claseNum() >= a)
            {
                op += a;
                salida1.Text = x.ToString();
            }
            else
            {
                salida1.Text = y.ToString();
            }
            if (op + b <= claseNum())
            {
                op += b;
                salida2.Text = x.ToString();
            }
            else
            {
                salida2.Text = y.ToString();
            }
            if (op + c <= claseNum())
            {
                op += c;
                salida3.Text = x.ToString();
            }
            else
            {
                salida3.Text = y.ToString();
            }
            if (op + d <= claseNum())
            {
                op += d;
                salida4.Text = x.ToString();
            }
            else
            {
                salida4.Text = y.ToString();
            }
            if (op + es <= claseNum())
            {
                op += es;
                salida5.Text = x.ToString();
            }
            else
            {
                salida5.Text = y.ToString();
            }
            if (op + f <= claseNum())
            {
                op += f;
                salida6.Text = x.ToString();
            }
            else
            {
                salida6.Text = y.ToString();
            }
            if (op + g <= claseNum())
            {
                op += g;
                salida7.Text = x.ToString();
            }
            else
            {
                salida7.Text = y.ToString();
            }
            if (op + h <= claseNum())
            {
                op += h;
                salida8.Text = x.ToString();
            }
            else
            {
                salida8.Text = y.ToString();
            }




            if (claseNum() >= 1 && claseNum() <= 126)
            {
                clase1.Text = "A";
                mascara1.Text = "255.0.0.0";
            }
            else if (claseNum() >= 128 && claseNum() <= 191)
            {
                clase1.Text = "B";
                mascara1.Text = "255.255.0.0";
            }
            else if (claseNum() >= 192 && claseNum() <= 223)
            {
                clase1.Text = "C";
                mascara1.Text = "255.255.255.0";
            }
            else if (claseNum() >= 224 && claseNum() <= 239)
            {
                clase1.Text = "D";
                mascara1.Text = "255.255.255.255";
            }
            else if (claseNum() >= 240 && claseNum() <= 255)
            {
                clase1.Text = "E";
                mascara1.Text = "255.255.255.255";
            }
            else
            {
                clase1.Text = "No es una IP valida";
                mascara1.Text = "";
            }
        }
    }
}
