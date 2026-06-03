using System;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab15Variant7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateTask1()
        {
            double x;
            double y;

            if (!double.TryParse(textBox1.Text, out x))
            {
                MessageBox.Show("Введіть правильне число x");
                return;
            }

            if (!double.TryParse(textBox2.Text, out y))
            {
                MessageBox.Show("Введіть правильне число y");
                return;
            }

            double znam = x + x * x / 4;

            if (znam == 0)
            {
                label3.Text = "Помилка: знаменник дорівнює нулю";
                return;
            }

            double viraz = (y - Math.Sqrt(Math.Abs(x))) * (x - y / znam);

            if (Math.Abs(viraz) == 0)
            {
                label3.Text = "Помилка: не можна обчислити ln(0)";
                return;
            }

            double result = Math.Log(Math.Abs(viraz));

            label3.Text = "Результат = " + result.ToString("F2");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalculateTask1();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CalculateTask1();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double n;
            if (!double.TryParse(textBox4.Text, out n))
            {
                MessageBox.Show("Введіть правильне число n");
                return;
            }

            double n1 = n;
            double n2 = n * n;
            double n3 = n * n * n;
            double n4 = n * n * n * n;

            label5.Text =
                "n^1 = " + n1.ToString("F2") + "\n" +
                "n^2 = " + n2.ToString("F2") + "\n" +
                "n^3 = " + n3.ToString("F2") + "\n" +
                "n^4 = " + n4.ToString("F2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double a;
            double b;
            double c;

            if (!double.TryParse(textBox3.Text, out a))
            {
                MessageBox.Show("Введіть правильне число a");
                return;
            }

            if (!double.TryParse(textBox6.Text, out b))
            {
                MessageBox.Show("Введіть правильне число b");
                return;
            }

            if (!double.TryParse(textBox5.Text, out c))
            {
                MessageBox.Show("Введіть правильне число c");
                return;
            }

            bool triangleExists = a > 0 && b > 0 && c > 0 &&
                                  a + b > c &&
                                  a + c > b &&
                                  b + c > a;

            bool isIsosceles = triangleExists && (a == b || a == c || b == c);

            label9.Text = isIsosceles.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int A;
            int B;

            if (!int.TryParse(textBox7.Text, out A))
            {
                MessageBox.Show("Введіть ціле число A");
                return;
            }

            if (!int.TryParse(textBox8.Text, out B))
            {
                MessageBox.Show("Введіть ціле число B");
                return;
            }

            int suma = A + B;

            if (suma > 32767)
            {
                label12.Text = "Переповнення: сума більша за 32767";
            }
            else
            {
                label12.Text = "Сума = " + suma;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int n;

            if (!int.TryParse(textBox9.Text, out n))
            {
                MessageBox.Show("Введіть натуральне число n");
                return;
            }

            if (n < 1)
            {
                label14.Text = "n має бути натуральним числом";
                return;
            }

            List<int> numbers = new List<int>();

            for (int i = 1; i <= n; i++)
            {
                int digits = i.ToString().Length;
                int mod = (int)Math.Pow(10, digits);

                if ((i * i) % mod == i)
                {
                    numbers.Add(i);
                }
            }

            if (numbers.Count == 0)
            {
                label14.Text = "Таких чисел немає";
            }
            else
            {
                label14.Text = string.Join(", ", numbers);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string[] lines = textBox10.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length < 2)
            {
                label15.Text = "Потрібно ввести мінімум 2 точки";
                return;
            }

            if (lines.Length > 30)
            {
                label15.Text = "Можна ввести не більше 30 точок";
                return;
            }

            List<PointF> points = new List<PointF>();

            foreach (string line in lines)
            {
                string[] parts = line.Split(new[] { ' ', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                {
                    label15.Text = "Помилка у рядку: " + line;
                    return;
                }

                float x;
                float y;

                if (!float.TryParse(parts[0], out x) || !float.TryParse(parts[1], out y))
                {
                    label15.Text = "Помилка у рядку: " + line;
                    return;
                }

                points.Add(new PointF(x, y));
            }

            double maxDistance = -1;
            int first = 0;
            int second = 1;

            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    double dx = points[i].X - points[j].X;
                    double dy = points[i].Y - points[j].Y;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    if (distance > maxDistance)
                    {
                        maxDistance = distance;
                        first = i;
                        second = j;
                    }
                }
            }

            label15.Text =
                "Найбільша відстань між точками №" + (first + 1) +
                " і №" + (second + 1) + "\n" +
                "Відстань = " + maxDistance.ToString("F2");
        }
        private void textBox11_TextChanged(object sender, EventArgs e)
        {
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string text = textBox11.Text.Trim();

            if (!text.EndsWith("."))
            {
                label17.Text = "Текст має закінчуватися крапкою";
                return;
            }

            char[] separators = { ' ', ',', ';', ':', '!', '?', '-', '\r', '\n', '\t', '.' };

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            List<string> resultWords = new List<string>();

            foreach (string word in words)
            {
                if (word.Length == 3)
                {
                    resultWords.Add(word);
                }
            }

            if (resultWords.Count == 0)
            {
                label18.Text = "Слів з трьох літер немає";
            }
            else
            {
                label18.Text = string.Join(", ", resultWords);
            }
        }
    }
}