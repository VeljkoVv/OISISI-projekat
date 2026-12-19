using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.DTO
{
    // Preuzeto iz MVCExample (Vezbe 7)
   public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja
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

        // Adresa se unosi kao jedan tekst u obliku: "Ulica Broj, Grad, Drzava"
        private string adresa = "";
        public string Adresa
        {
            get
            {
                return adresa;
            }
            set
            {
                if (value != adresa)
                {
                    adresa = value;
                    OnPropertyChanged("Adresa");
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

        public string Error => string.Empty;

        private Regex _EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ime")
                {
                    if (string.IsNullOrWhiteSpace(Ime))
                        return "Ime je obavezno.";
                }
                else if (columnName == "Prezime")
                {
                    if (string.IsNullOrWhiteSpace(Prezime))
                        return "Prezime je obavezno.";
                }
                else if (columnName == "DatumRodjenja")
                {
                    if (DatumRodjenja == null)
                        return "Datum rodjenja je obavezan.";
                    if (DatumRodjenja >= DateTime.Today)
                        return "Datum rodjenja mora biti u proslosti.";
                }
                else if (columnName == "Adresa")
                {
                    if (string.IsNullOrWhiteSpace(Adresa))
                        return "Adresa je obavezna.";
                    if (!IsAdresaValid())
                        return "Format: Ulica Broj, Grad, Drzava";
                }
                else if (columnName == "Telefon")
                {
                    if (string.IsNullOrWhiteSpace(Telefon))
                        return "Telefon je obavezan.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrWhiteSpace(Email))
                        return "E-mail je obavezan.";
                    if (!_EmailRegex.IsMatch(Email))
                        return "E-mail nije u ispravnom formatu.";
                }
                else if (columnName == "BrojLicneKarte")
                {
                    if (string.IsNullOrWhiteSpace(BrojLicneKarte))
                        return "Broj licne karte je obavezan.";
                }
                else if (columnName == "GodineIskustva")
                {
                    if (GodineIskustva < 0)
                        return "Godine iskustva ne mogu biti negativne.";
                }
                return string.Empty;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Ime", "Prezime", "DatumRodjenja", "Adresa", "Telefon", "Email", "BrojLicneKarte", "GodineIskustva"
        };

        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (!string.IsNullOrEmpty(this[property]))
                        return false;
                }

                return true;
            }
        }

        // Adresa je ispravna ako ima tri dela odvojena zarezom
        private bool IsAdresaValid()
        {
            string[] delovi = Adresa.Split(',');
            if (delovi.Length != 3)
                return false;
            foreach (string deo in delovi)
            {
                if (string.IsNullOrWhiteSpace(deo))
                    return false;
            }
            return delovi[0].Trim().LastIndexOf(' ') > 0;
        }

        public Autor ToAutor()
        {
            return new Autor(ime, prezime, datumRodjenja ?? DateTime.MinValue, adresaId, telefon, email, brojLicneKarte, godineIskustva);
        }

        public Adresa ToAdresa()
        {
            string[] delovi = adresa.Split(',');
            string ulicaIBroj = delovi[0].Trim();
            int poslednjiRazmak = ulicaIBroj.LastIndexOf(' ');
            string ulica = ulicaIBroj.Substring(0, poslednjiRazmak);
            string broj = ulicaIBroj.Substring(poslednjiRazmak + 1);
            return new Adresa(ulica, broj, delovi[1].Trim(), delovi[2].Trim());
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

        public AutorDTO(Autor autor, Adresa? adresaAutora) : this(autor)
        {
            if (adresaAutora != null)
            {
                adresa = $"{adresaAutora.Ulica} {adresaAutora.Broj}, {adresaAutora.Grad}, {adresaAutora.Drzava}";
            }
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                if (name != "IsValid")
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
                }
            }
        }
    }
}