using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.View
{
    // Po uzoru na AddVehicle iz ValidationExample (Vezbe 8) i AddAutor
    public partial class AddKnjiga : Window
    {
        public KnjigaDTO Knjiga { get; set; }

        // Izdavaci za ComboBox
        public List<Izdavac> Izdavaci { get; set; }

        private KnjigaController knjigaController;

        public AddKnjiga(KnjigaController knjigaController)
        {
            InitializeComponent();
            this.knjigaController = knjigaController;
            Izdavaci = knjigaController.GetIzdavaci();
            Knjiga = new KnjigaDTO();
            Knjiga.ZauzetiIsbn = knjigaController.GetZauzetiIsbn(0);
            Knjiga.PostojeciIzdavaci = Izdavaci.Select(i => i.Id).ToList();
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            knjigaController.Add(Knjiga.ToKnjiga());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
