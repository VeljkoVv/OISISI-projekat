using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.View
{
    // Po uzoru na AddVehicle iz ValidationExample (Vezbe 8) i EditAutor
    public partial class EditPosetilac : Window
    {
        // Kopija podataka izabranog posetioca, model se menja tek kada se klikne Potvrdi
        public PosetilacDTO Posetilac { get; set; }

        public List<StatusPosetioca> Statusi { get; set; }

        private PosetilacController posetilacController;

        public EditPosetilac(PosetilacController posetilacController, PosetilacDTO posetilac)
        {
            InitializeComponent();
            this.posetilacController = posetilacController;
            Statusi = new List<StatusPosetioca> { StatusPosetioca.Redovan, StatusPosetioca.Vip };
            Posetilac = posetilac;
            // Broj karte posetioca koji se menja ne racuna se kao zauzet
            Posetilac.ZauzetiBrojeviKarata = posetilacController.GetZauzetiBrojeviKarata(posetilac.Id);
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // ToPosetilac prenosi i Id, pa se menja postojeci posetilac
            posetilacController.Update(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
