using System.IO.Pipes;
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

namespace PeopleProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        People people = new People();
        public string ageText;
        public string minAgeText;
        public string maxAgeText;

        public MainWindow()
        {
            InitializeComponent();
        }
        private void textBoxChangedHelper(TextBox textBox, string aget)
        {
            if (!int.TryParse(textBox.Text, out _) || textBox.Text.Length == 4)
            {
                textBox.Text = aget;
                textBox.SelectionStart = textBox.Text.Length;
            }
            else
            {
                aget = textBox.Text;
            }
        }
        private void submitButton_Click(object sender, RoutedEventArgs e)
        {
            int eletkor;
            if (ageTextBox.Text != "" && int.Parse(ageTextBox.Text) >= 0 && int.Parse(ageTextBox.Text) <= 140)
            {
                eletkor = int.Parse(ageTextBox.Text);
                people.UjSzemely(eletkor);
                MessageBox.Show("Sikerült a hozzáadás.");
            }
            else
            {
                MessageBox.Show("Érvényes életkort adjon meg");
            }
            ageText = "";
            ageTextBox.Text = "";
        }

        private void ageTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            textBoxChangedHelper(ageTextBox, ageText);
        }

        private void gridChangerButton_Click(object sender, RoutedEventArgs e)
        {
            if (submitGrid.Visibility.ToString() == "Visible")
            {
                submitGrid.Visibility = Visibility.Collapsed;
                displayGrid.Visibility = Visibility.Visible;
            }
            else
            {
                displayGrid.Visibility = Visibility.Collapsed;
                submitGrid.Visibility = Visibility.Visible;
            }
        }

        private void displayListButton_Click(object sender, RoutedEventArgs e)
        {
            listListBox.Items.Clear();
            List<int> eletkorok = people.eletkorok;
            foreach (var eletkor in eletkorok)
            {
                listListBox.Items.Add(eletkor);
            }
        }

        private void minAgeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            textBoxChangedHelper(minAgeTextBox, minAgeText);

        }

        private void maxAgeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            textBoxChangedHelper(maxAgeTextBox, maxAgeText);

        }

        private void avgButton_Click(object sender, RoutedEventArgs e)
        {
            if (minAgeTextBox.Text != "" && maxAgeTextBox.Text != "")
            {
                try { 
                double atlag = people.AtlagEletkor(int.Parse(minAgeTextBox.Text), int.Parse(maxAgeTextBox.Text));
                    MessageBox.Show(atlag.ToString());
                } catch (ArgumentException ex) {
                    minAgeTextBox.Text = "";
                    maxAgeTextBox.Text = "";
                    minAgeText = "";
                    maxAgeText = "";
                    MessageBox.Show(ex.Message);
                } catch (InvalidOperationException ex) {
                    MessageBox.Show(ex.Message);
                    minAgeTextBox.Text = "";
                    maxAgeTextBox.Text = "";
                    minAgeText = "";
                    maxAgeText = "";
                }
            }
            else
            {
                MessageBox.Show("Mindkét mező kitöltése kötelező");
            }
            minAgeTextBox.Text = "";
            maxAgeTextBox.Text = "";
            minAgeText = "";
            maxAgeText = "";
        }
    }
}