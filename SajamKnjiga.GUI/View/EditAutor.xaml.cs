using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.View
{
    // Zasnovano na AddVehicle iz ValidationExample (Vezbe 8)
    public partial class EditAutor : Window
    {
        public AutorDTO Autor { get; set; }

        private AutorController autorController;

        public EditAutor(AutorController autorController, AutorDTO autor)
        {
            InitializeComponent();
            DataContext = this;
            Autor = autor;
            this.autorController = autorController;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Autor izmenjeni = Autor.ToAutor();
            izmenjeni.Id = Autor.Id;
            autorController.Update(izmenjeni, Autor.ToAdresa());
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}