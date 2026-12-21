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
using System.Windows.Threading;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;
using SajamKnjiga.GUI.View;

namespace SajamKnjiga.GUI
{
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
        public PosetilacDTO? SelectedPosetilac { get; set; }
        private PosetilacController posetilacController;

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

            
            Posetioci = new ObservableCollection<PosetilacDTO>();
            posetilacController = new PosetilacController();
            posetilacController.Subscribe(this);

            Autori = new ObservableCollection<AutorDTO>();
            autorController = new AutorController();
            autorController.Subscribe(this);

            Knjige = new ObservableCollection<KnjigaDTO>();
            knjigaController = new KnjigaController();
            knjigaController.Subscribe(this);

            DataContext = this;

            Update();

            // Status bar: vreme se osvezava svake sekunde
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            PrikaziDatumIVreme();
            // Naziv taba se prvi put upisuje tek kada se prozor ucita
            Loaded += MainWindow_Loaded;
        }

        public void Update()
        {
            Posetioci.Clear();
            foreach (Posetilac posetilac in posetilacController.GetAll())
            {
                // Uz posetioca se prikazuje i njegova adresa u citljivom obliku
                Adresa? adresa = posetilacController.GetAdresa(posetilac.AdresaId);
                Posetioci.Add(new PosetilacDTO(posetilac, adresa));
            }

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

        // Koristi se i za dugme Toolbar-a i za stavku menija File -> New
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab)
            {
                AddPosetilac addPosetilac = new AddPosetilac(posetilacController);
                addPosetilac.Owner = this;
                addPosetilac.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == AutoriTab)
            {
                AddAutor addAutor = new AddAutor(autorController);
                addAutor.Owner = this;
                addAutor.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == KnjigeTab)
            {
                AddKnjiga addKnjiga = new AddKnjiga(knjigaController);
                addKnjiga.Owner = this;
                addKnjiga.ShowDialog();
            }
        }

        // Koristi se i za dugme Toolbar-a i za stavku menija Edit -> Edit
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za izmenu.");
                    return;
                }

                // Forma dobija novi DTO napravljen od posetioca iz kontrolera,
                // pa Odustani ne menja ni model ni tabelu
                Posetilac? posetilac = posetilacController.GetById(SelectedPosetilac.Id);
                if (posetilac == null)
                {
                    return;
                }
                Adresa? adresa = posetilacController.GetAdresa(posetilac.AdresaId);

                EditPosetilac editPosetilac = new EditPosetilac(posetilacController, new PosetilacDTO(posetilac, adresa));
                editPosetilac.Owner = this;
                editPosetilac.ShowDialog();
            }
            else if (MainTabControl.SelectedItem == AutoriTab)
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
            else if (MainTabControl.SelectedItem == KnjigeTab)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za izmenu.");
                    return;
                }

                Knjiga? knjiga = knjigaController.GetById(SelectedKnjiga.Id);
                if (knjiga == null)
                {
                    return;
                }

                EditKnjiga editKnjiga = new EditKnjiga(knjigaController, new KnjigaDTO(knjiga));
                editKnjiga.Owner = this;
                editKnjiga.ShowDialog();
            }
        }

        // Po uzoru na MVCExample (Vezbe 7)
        // Koristi se i za dugme Toolbar-a i za stavku menija Edit -> Delete
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za brisanje.");
                    return;
                }

                string poruka = $"Da li ste sigurni da želite da obrišete posetioca {SelectedPosetilac.Ime} {SelectedPosetilac.Prezime}?";
                int brojKupovina = posetilacController.GetBrojKupovina(SelectedPosetilac.Id);
                if (brojKupovina > 0)
                {
                    poruka += $"\nBiće obrisane i kupovine ovog posetioca ({brojKupovina}).";
                }

                MessageBoxResult result = MessageBox.Show(poruka,
                    "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    posetilacController.Delete(SelectedPosetilac.Id);
                }
            }
            else if (MainTabControl.SelectedItem == AutoriTab)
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

        // ===== Menu Bar (specifikacija 8.6) =====

        // Svaka izmena se odmah cuva u CSV datoteke kroz DAO klase (Add, Update, Remove),
        // pa Save ne upisuje nista novo, vec samo obavestava korisnika
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sve izmene se automatski čuvaju u datotekama prilikom dodavanja, izmene i brisanja.\nTrenutno stanje aplikacije je sačuvano.",
                "Čuvanje", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = PosetiociTab;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = KnjigeTab;
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedItem = AutoriTab;
        }

        // Prozor za upravljanje izdavacima nije deo druge kontrolne tacke
        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Prozor za upravljanje izdavačima biće dodat u narednoj fazi projekta.",
                "Izdavači", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sajam knjiga\n" +
                "Verzija 1.0\n\n" +
                "Desktop aplikacija namenjena referentu sajma knjiga za evidenciju posetilaca, autora i knjiga.\n\n" +
                "Autori:\n" +
                "Veljko Vranić - student, Fakultet tehničkih nauka u Novom Sadu\n" +
                "Pavle Ristić - student, Fakultet tehničkih nauka u Novom Sadu",
                "O aplikaciji", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ===== Status Bar (specifikacija 8.8) =====

        private DispatcherTimer timer;

        private void Timer_Tick(object? sender, EventArgs e)
        {
            PrikaziDatumIVreme();
        }

        private void PrikaziDatumIVreme()
        {
            DateTime sada = DateTime.Now;
            DatumTextBlock.Text = sada.ToString("dd.MM.yyyy.");
            VremeTextBlock.Text = sada.ToString("HH:mm:ss");
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PrikaziAktivniTab();
        }

        // SelectionChanged stize i kada se promeni izabrani red u nekoj tabeli (dogadjaj se propagira navise),
        // pa se naziv taba uvek cita iz MainTabControl.SelectedItem
        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Dogadjaj stize i dok se prozor jos kreira (InitializeComponent), tada se preskace
            if (IsLoaded)
            {
                PrikaziAktivniTab();
            }
        }

        private void PrikaziAktivniTab()
        {
            if (MainTabControl.SelectedItem is TabItem tab)
            {
                AktivniTabTextBlock.Text = tab.Header.ToString();
            }
        }
    }
}