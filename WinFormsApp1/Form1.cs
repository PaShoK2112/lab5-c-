namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        double f(double x, ref int k1)
        {
            switch (k1)
            {
                case 0: return x * x - 4;
                case 1: return 3 * x - 4 * Math.Log(x) - 5;
                case 2: return x * x * x - 8;
            }
            return 0;
        }

        double fp(double x, double d, ref int k1)  // перша похідна 
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        double f2p(double x, double d, ref int k1)  // друга похідна 
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        void MDP(double a, double b, double Eps, ref int k1)
        {
            double c = 0, Fc;
            int L = 0;

            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++;
                Fc = f(c, ref k1);

                if (Math.Abs(Fc) < Eps)
                {
                    textBox5.Text = c.ToString();
                    textBox6.Text = L.ToString();
                    return;
                }

                if (f(a, ref k1) * Fc > 0) a = c;
                else b = c;
            }

            textBox5.Text = c.ToString();
            textBox6.Text = L.ToString();
            label10.Text = "К-ть поділів =";
        }

        // --- Метод Ньютона (void)

        void MN(double a, double b, double Eps, ref int k1, int Kmax)
        {
            double x, Dx, D;
            int i;
            int L = 0;
            D = Eps / 100.0;
            x = b;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                MessageBox.Show("Збіжність не гарантована");

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x, ref k1) / fp(x, D, ref k1);
                x = x - Dx;
                if (Math.Abs(Dx) < Eps)
                {
                    textBox5.Text = x.ToString();
                    textBox6.Text = i.ToString();
                    label10.Text = "К-ть ітерац. =";
                    return;
                }
            }

            MessageBox.Show("За задану кількість ітерацій кореня не знайдено");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int L, k = -1, Kmax = 0, m = -1;
            double D = 0, Eps = 0, a = 0, b = 0;
            L = 0;
            // вибір чисельного методу через RadioButton
            if (radioButton1.Checked)
            {
                m = 0;  // метод ділення навпіл
                label7.Visible = false;
                textBox4.Visible = false;
            }
            else if (radioButton2.Checked)
            {
                m = 1;  // метод Ньютона
                label7.Visible = true;
                textBox4.Visible = true;
                textBox4.Enabled = true;
            }
            else
            {
                MessageBox.Show("Оберіть метод !");
                return;
            }


            textBox1.Enabled = true;
            textBox2.Enabled = true;

            // вибір нелінійного рівняння через RadioButton
            if (radioButton3.Checked)
                k = 0;
            else if (radioButton4.Checked)
                k = 1;
            else if (radioButton5.Checked)
                k = 2;  // якщо додасте третє рівняння
            else
            {
                MessageBox.Show("Оберіть рівняння !");
                return;
            }


            // Перевіряємо правильність введення вхідних даних 
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть число в textBox1");
                textBox1.Focus();
                return;
            }
            a = Convert.ToDouble(textBox1.Text);

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введіть число в textBox2");
                textBox2.Focus();
                return;
            }
            b = Convert.ToDouble(textBox2.Text);

            // переставляємо якщо a > b
            if (a > b)
            {
                D = a;
                a = b;
                b = D;   // міняємо місцями a і b 
                textBox1.Text = Convert.ToString(a);
                textBox2.Text = Convert.ToString(b);
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введіть число в textBox3");
                textBox3.Focus();
                return;
            }
            Eps = Convert.ToDouble(textBox3.Text);

            // Похибка Eps не повинна бути більшою за 0.1 або меншою за 0 
            if ((Eps > 1e-1) || (Eps <= 0))
            {
                Eps = 1e-4;    // задаємо примусово Eps = 0.0001 
                textBox3.Text = Convert.ToString(Eps);
            }

            // --- обробка для методу ділення навпіл (MDP) ---
            if (m == 0)
            {
                if ((f(a, ref k)) * (f(b, ref k)) > 0)  // чи є корінь на інтервалі [a, b] 
                {
                    MessageBox.Show("Введіть правильний інтервал [a, b]!");
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox1.Focus();
                    return;
                }

                // Перевіряємо, чи межі інтервалу [a, b] не є поблизу кореня 
                if (Math.Abs(f(a, ref k)) < Eps)
                {
                    textBox5.Text = Convert.ToString(a);
                    textBox6.Text = Convert.ToString(L);
                    return;
                }

                if (Math.Abs(f(b, ref k)) < Eps)
                {
                    textBox5.Text = Convert.ToString(b);
                    textBox6.Text = Convert.ToString(L);
                    return;
                }

                // виклик методу ділення навпіл
                MDP(a, b, Eps, ref k);
                label10.Text = "К-ть поділів =";
                return;
            }

            // --- обробка для методу Ньютона (MN) ---
            if (m == 1)
            {
                if (string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Введіть число в textBox4 (Kmax)");
                    textBox4.Focus();
                    return;
                }
                Kmax = Convert.ToInt32(textBox4.Text);

                // Викликаємо MN (внутрішньо MN вже обчислює D = Eps/100)
                MN(a, b, Eps, ref k, Kmax);
                label10.Text = "К-ть ітерац.=";
                return;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox2.Clear();
            textBox3.Clear(); textBox4.Clear();
            textBox5.Clear(); textBox6.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}