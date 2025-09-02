using System.Diagnostics;
using System.Numerics;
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

namespace FirstDegreeEquationSolver
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //finished, tested
        public MainWindow()
        {
            InitializeComponent();
        }

        //finished, tested
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FirstNumeratorTextBox.Focus();
        }

        //finished, tested
        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            BigInteger firstNumerator;
            bool succeeded1 = BigInteger.TryParse(FirstNumeratorTextBox.Text, out firstNumerator);
            if (!succeeded1)
            {
                MessageBox.Show("Invalid parameter.", "Solve", MessageBoxButton.OK, MessageBoxImage.Warning);
                FirstNumeratorTextBox.Focus();
                FirstNumeratorTextBox.SelectAll();
                ResultStackPanel.Visibility = Visibility.Hidden;
                return;
            }
            BigInteger firstDenominator;
            bool succeeded2 = BigInteger.TryParse(FirstDenominatorTextBox.Text, out firstDenominator);
            if (!succeeded2 || firstDenominator == 0)
            {
                MessageBox.Show("Invalid parameter.", "Solve", MessageBoxButton.OK, MessageBoxImage.Warning);
                FirstDenominatorTextBox.Focus();
                FirstDenominatorTextBox.SelectAll();
                ResultStackPanel.Visibility = Visibility.Hidden;
                return;
            }
            BigInteger secondNumerator;
            bool succeeded3 = BigInteger.TryParse(SecondNumeratorTextBox.Text, out secondNumerator);
            if (!succeeded3)
            {
                MessageBox.Show("Invalid parameter.", "Solve", MessageBoxButton.OK, MessageBoxImage.Warning);
                SecondNumeratorTextBox.Focus();
                SecondNumeratorTextBox.SelectAll();
                ResultStackPanel.Visibility = Visibility.Hidden;
                return;
            }
            BigInteger secondDenominator;
            bool succeeded4 = BigInteger.TryParse(SecondDenominatorTextBox.Text, out secondDenominator);
            if (!succeeded4 || secondDenominator == 0)
            {
                MessageBox.Show("Invalid parameter.", "Solve", MessageBoxButton.OK, MessageBoxImage.Warning);
                SecondDenominatorTextBox.Focus();
                SecondDenominatorTextBox.SelectAll();
                ResultStackPanel.Visibility = Visibility.Hidden;
                return;
            }
            Fraction a = new Fraction(firstNumerator, firstDenominator);
            Fraction b = new Fraction(secondNumerator, secondDenominator);
            FirstDegreeEquation equation = new FirstDegreeEquation(a, b);
            FirstDegreeEquationSolution solution = equation.Solve();
            ResultTextBox.Text = solution.ToString();
            ResultStackPanel.Visibility = Visibility.Visible;
            MessageBox.Show("Solved.", "Solve", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}