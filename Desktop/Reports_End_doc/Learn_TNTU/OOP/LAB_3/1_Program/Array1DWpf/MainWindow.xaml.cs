
using System;
using System.Numerics;
using System.Windows;

namespace Array1DWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Введення та перевірка розміру масиву
            int n;

            if (!int.TryParse(txtN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Некоректний розмір масиву!");
                return;
            }

            int k;

            if (!int.TryParse(txtK.Text, out k) || k < 1 || k > n)
            {
                MessageBox.Show("Некоректне значення K! Введіть число від 1 до N.");
                return;
            }

            double[] arr = new double[n];

            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                double x = -28.35 + rand.NextDouble() * (12.91 - (-28.35));

                arr[i] = Math.Round(x, 2);
            }

            txtInitial.Text = string.Join("    ", arr);

            // 1. Добуток індексів від'ємних елементів
            BigInteger product = 1;
            bool found = false;

            for (int i = 0; i < n; i++)
            {
                if (arr[i] < 0)
                {
                    product *= i;
                    found = true;
                }
            }

            if (!found)
            {
                txtProduct.Text = "Немає від'ємних чисел!";
            }
            else
            {
                txtProduct.Text = "Результат: " + product;
            }

            double temp;

            for (int i = 0; i < k; i++)
            {
                int maxIndex = i;

                for (int j = i + 1; j < k; j++)
                {
                    if (arr[maxIndex] < arr[j])
                    {
                        maxIndex = j;
                    }
                }

                temp = arr[i];
                arr[i] = arr[maxIndex];
                arr[maxIndex] = temp;
            }

            txtSorted.Text = string.Join("    ", arr);
        }
    }
}
