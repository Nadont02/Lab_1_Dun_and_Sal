using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_1_Dun_and_Sal
{
    public partial class MainWindow : Window
    {
        private TextBox[] txtP;
        private TextBox[] txtF;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            panelArrays.Children.Clear();

            if (!int.TryParse(txtN.Text, out int N) || !int.TryParse(txtK.Text, out int K) ||
                N <= 0 || K <= 0)
            {
                MessageBox.Show("N и K должны быть положительными целыми числами.");
                return;
            }


            var stackP = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            stackP.Children.Add(new TextBlock { Text = $"Введите p[1..{N}]:" });
            txtP = new TextBox[N];
            var wrapP = new WrapPanel();
            for (int i = 0; i < N; i++)
            {
                var box = new TextBox { Width = 60, Margin = new Thickness(3), Tag = i };
                txtP[i] = box;
                wrapP.Children.Add(box);
            }
            stackP.Children.Add(wrapP);
            panelArrays.Children.Add(stackP);


            var stackF = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            stackF.Children.Add(new TextBlock { Text = $"Введите f[1..{K}]:" });
            txtF = new TextBox[K];
            var wrapF = new WrapPanel();
            for (int j = 0; j < K; j++)
            {
                var box = new TextBox { Width = 60, Margin = new Thickness(3), Tag = j };
                txtF[j] = box;
                wrapF.Children.Add(box);
            }
            stackF.Children.Add(wrapF);
            panelArrays.Children.Add(stackF);
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtN.Text, out int N) || !int.TryParse(txtK.Text, out int K) ||
                !double.TryParse(txtX.Text, out double x) || !double.TryParse(txtY.Text, out double y))
            {
                MessageBox.Show("Проверьте корректность ввода N, K, x, y.");
                return;
            }

            if (txtP == null || txtP.Length != N || txtF == null || txtF.Length != K)
            {
                MessageBox.Show("Сначала сгенерируйте поля ввода массивов.");
                return;
            }

            double[] p = new double[N];
            double[] f = new double[K];

            try
            {
                for (int i = 0; i < N; i++)
                    p[i] = double.Parse(txtP[i].Text);
                for (int j = 0; j < K; j++)
                    f[j] = double.Parse(txtF[j].Text);
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных массивов.");
                return;
            }

            double Z = 0.0;
            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    double numerator = p[i - 1] * Math.Pow(x, 3) + f[j - 1] * Math.Pow(y, 2);
                    double denominator = i * j;
                    Z += numerator / denominator;
                }
            }

            txtResult.Text = $"Результат: Z = {Z:F4}";
        }
    }
}