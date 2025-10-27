using System.Collections.ObjectModel;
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

namespace Pet_registry
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<string> Especies { get; set; }
        public string EspecieEscolhida { get; set; }

        public ObservableCollection<Animal> AnimaisDisponiveis { get; set; }
        public Animal AnimalSelecionado { get; set; }


        public MainWindow()
        {
            InitializeComponent();
            Especies = new List<string> { "Gato", "Cachorro" };
            AnimaisDisponiveis = Animal.Animals;
            myGrid.ItemsSource = Animal.Animals;
            DataContext = this;
        }


        private void nomeLabel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            nomeInput.Focus();
        }


        private void idadeLabel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            idadeInput.Focus();
        }


        private void especieLabel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            especieInput.IsDropDownOpen = true;
        }


        private void cadastrarButton_Click(object sender, RoutedEventArgs e)
        {
            String nomeParaCadastro = nomeInput.Text;
            int idadeParaCadastro = 0;
            string especieParaCadastro = especieInput.SelectedItem?.ToString();
            bool check = true;

            if (String.IsNullOrWhiteSpace(nomeParaCadastro))
            {
                check = false;
                nomeErro.Text = "Insira um Nome válido";
            }
            else
            {
                nomeErro.Text = "";
            }

            if (int.TryParse(idadeInput.Text, out int idadeConvertida))
            {
                idadeParaCadastro = idadeConvertida;
                idadeErro.Text = "";
            }
            else
            {
                check = false;
                idadeErro.Text = "Insira uma Idade válida";
            }

            if (String.IsNullOrWhiteSpace(especieParaCadastro))
            {
                check = false;
                especieErro.Text = "Insira uma Especie válido";
            }
            else
            {
                especieErro.Text = "";
            }

            if (check)
            {
                if (EspecieEscolhida.Equals("Cachorro"))
                {
                    Animal animalzin = new Dog(nomeParaCadastro, idadeParaCadastro);
                }
                else
                {
                    Animal animalzin = new Cat(nomeParaCadastro, idadeParaCadastro);
                }
                cadastroConfirmado.Text = " Cadastro Realizado!";
                nomeInput.Text = "";
                idadeInput.Text = "";
                especieInput.SelectedIndex = -1;
            }
            else
            {
                cadastroConfirmado.Text = "";
            }

        }


        private void deletarButton_Click(object sender, RoutedEventArgs e)
        {
            AnimalSelecionado.DeleteAnimal();
        }

        private void totalButton_Click(object sender, RoutedEventArgs e)
        {
            int total = 0;

            foreach(Animal animal in Animal.Animals)
            {
                total += animal.GetFee();
            }
            String fraseTotal = total.ToString() + ",00 R$";
            totalText.Text = fraseTotal;
        }
    }
}