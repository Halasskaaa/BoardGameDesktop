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

namespace BoardGameDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgBoardGames.ItemsSource = Database.GetBoardGames();
                cbCategory.ItemsSource = Database.GetCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nem sikerült kapcsolódni azz adatbázishoz!\n" + ex.Message, "Adatbázis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text) || cbCategory.SelectedItem == null || string.IsNullOrWhiteSpace(tbPlayers.Text))
            {
                MessageBox.Show("Minden mező kitöltése kötelező");
                return;
            }

            if(!int.TryParse(tbPlayers.Text, out int players) || players < 1)
            {
                MessageBox.Show("A játékosok számának pozitív egész számnak kell lennie.");
                return;
            }
            Database.AddBoardGame(tbName.Text, cbCategory.Text, players);
            dgBoardGames.ItemsSource = Database.GetBoardGames();

            tbName.Clear();
            cbCategory.SelectedIndex = -1;
            tbPlayers.Clear();

            MessageBox.Show("Sikeres hozzáadás!"); return;
        }
    }
}