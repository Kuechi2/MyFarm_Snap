using System.Windows;

namespace MyFarm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Animal> AnimalList = new();
        public MainWindow()
        {
            InitializeComponent();
            Tierliste.ItemsSource = AnimalList;
        }

        private void NeuClick(object sender, RoutedEventArgs e)
        {
            Animal Tier = new(UiName.Text, int.Parse(UiAlter.Text));
            AnimalList.Add(Tier);

            Tierliste.ItemsSource = AnimalList;
            Tierliste.Items.Refresh();
        }


        private void GreetClick(object sender, RoutedEventArgs e)
        {
            AnimalList[0].Grüsse();
            MessageBox.Show(Tierliste.SelectedIndex.ToString());
        }

    }
}