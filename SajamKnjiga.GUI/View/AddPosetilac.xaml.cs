using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.View
{
    // Po uzoru na AddVehicle iz ValidationExample (Vezbe 8) i AddAutor
    public partial class AddPosetilac : Window
    {
        public PosetilacDTO Posetilac { get; set; }

        // Vrednosti za ComboBox sa statusom posetioca
        public List<StatusPosetioca> Statusi { get; set; }

        private PosetilacController posetilacController;

        public AddPosetilac(PosetilacController posetilacController)
        {
            InitializeComponent();
            this.posetilacController = posetilacController;
            Statusi = new List<StatusPosetioca> { StatusPosetioca.Redovan, StatusPosetioca.Vip };
            Posetilac = new PosetilacDTO();
            Posetilac.ZauzetiBrojeviKarata = posetilacController.GetZauzetiBrojeviKarata(0);
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            posetilacController.Add(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
