using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    // Preuzeto iz ValidationExample (Vezbe 8)
    public partial class AddAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private AutorController autorController;

        public AddAutor(AutorController autorController)
        {
            InitializeComponent();
            DataContext = this;
            Autor = new AutorDTO();
            this.autorController = autorController;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}