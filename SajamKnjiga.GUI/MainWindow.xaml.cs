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
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;
using SajamKnjiga.GUI.View;

namespace SajamKnjiga.GUI
{
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<AutorDTO> Autori { get; set; }
        public AutorDTO? SelectedAutor { get; set; }
        private AutorController autorController;

        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }
        private KnjigaController knjigaController;

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 3 / 4;
            Height = SystemParameters.PrimaryScreenHeight * 3 / 4;

            DataContext = this;
            Autori = new ObservableCollection<AutorDTO>();
            autorController = new AutorController();
            autorController.Subscribe(this);

            Knjige = new ObservableCollection<KnjigaDTO>();
            knjigaController = new KnjigaController();
            knjigaController.Subscribe(this);

            Update();
        }

        public void Update()
        {
            Autori.Clear();
            foreach (Autor autor in autorController.GetAll())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Knjige.Clear();
            foreach (Knjiga knjiga in knjigaController.GetAll())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == AutoriTab)
            {
                AddAutor addAutor = new AddAutor(autorController);
                addAutor.Owner = this;
                addAutor.ShowDialog();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == AutoriTab)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberite autora za izmenu.");
                    return;
                }

                Autor? autor = autorController.GetById(SelectedAutor.Id);
                if (autor == null)
                {
                    return;
                }
                Adresa? adresa = autorController.GetAdresa(autor.AdresaId);

                EditAutor editAutor = new EditAutor(autorController, new AutorDTO(autor, adresa));
                editAutor.Owner = this;
                editAutor.ShowDialog();
            }
        }

        // Po uzoru na MVCExample (Vezbe 7)
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == AutoriTab)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberite autora za brisanje.");
                    return;
                }

                Izdavac? izdavac = autorController.GetIzdavacJeSef(SelectedAutor.Id);
                if (izdavac != null)
                {
                    MessageBox.Show($"Autor je šef izdavača \"{izdavac.Naziv}\" i ne može biti obrisan.",
                        "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete autora {SelectedAutor.Ime} {SelectedAutor.Prezime}?",
                    "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    autorController.Delete(SelectedAutor.Id);
                }
            }
            else if (MainTabControl.SelectedItem == KnjigeTab)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za brisanje.");
                    return;
                }

                if (knjigaController.HasKupovine(SelectedKnjiga.Id))
                {
                    MessageBox.Show($"Knjiga \"{SelectedKnjiga.Naziv}\" ima kupovine i ne može biti obrisana.",
                        "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBoxResult result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete knjigu \"{SelectedKnjiga.Naziv}\"?",
                    "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    knjigaController.Delete(SelectedKnjiga.Id);
                }
            }
        }
    }
}