using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.DTO
{
    // Preuzeto iz MVCExample (Vezbe 7)
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string ime = "";
        public string Ime
        {
            get
            {
                return ime;
            }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime = "";
        public string Prezime
        {
            get
            {
                return prezime;
            }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime datumRodjenja;
        public DateTime DatumRodjenja
        {
            get
            {
                return datumRodjenja;
            }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private int adresaId;
        public int AdresaId
        {
            get
            {
                return adresaId;
            }
            set
            {
                if (value != adresaId)
                {
                    adresaId = value;
                    OnPropertyChanged("AdresaId");
                }
            }
        }

        private string telefon = "";
        public string Telefon
        {
            get
            {
                return telefon;
            }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }

        private string email = "";
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private string brojLicneKarte = "";
        public string BrojLicneKarte
        {
            get
            {
                return brojLicneKarte;
            }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }
        }

        private int godineIskustva;
        public int GodineIskustva
        {
            get
            {
                return godineIskustva;
            }
            set
            {
                if (value != godineIskustva)
                {
                    godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        public Autor ToAutor()
        {
            return new Autor(ime, prezime, datumRodjenja, adresaId, telefon, email, brojLicneKarte, godineIskustva);
        }

        public AutorDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            ime = autor.Ime;
            prezime = autor.Prezime;
            datumRodjenja = autor.DatumRodjenja;
            adresaId = autor.AdresaId;
            telefon = autor.Telefon;
            email = autor.Email;
            brojLicneKarte = autor.BrojLicneKarte;
            godineIskustva = autor.GodineIskustva;
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}