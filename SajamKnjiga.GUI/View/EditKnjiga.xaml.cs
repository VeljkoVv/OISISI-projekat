using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.View
{
    // Po uzoru na AddVehicle iz ValidationExample (Vezbe 8) i EditAutor
    public partial class EditKnjiga : Window
    {
        // Kopija podataka izabrane knjige, model se menja tek kada se klikne Potvrdi
        public KnjigaDTO Knjiga { get; set; }

        public List<Izdavac> Izdavaci { get; set; }

        private KnjigaController knjigaController;

        public EditKnjiga(KnjigaController knjigaController, KnjigaDTO knjiga)
        {
            InitializeComponent();
            this.knjigaController = knjigaController;
            Izdavaci = knjigaController.GetIzdavaci();
            Knjiga = knjiga;
            // ISBN knjige koja se menja ne racuna se kao zauzet
            Knjiga.ZauzetiIsbn = knjigaController.GetZauzetiIsbn(knjiga.Id);
            Knjiga.PostojeciIzdavaci = Izdavaci.Select(i => i.Id).ToList();
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // ToKnjiga prenosi i Id, pa se menja postojeca knjiga
            knjigaController.Update(Knjiga.ToKnjiga());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
