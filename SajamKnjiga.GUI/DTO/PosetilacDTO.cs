using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.DTO
{
    // Po uzoru na VehicleDTO iz ValidationExample (Vezbe 8) i AutorDTO
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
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

        // Adresa se unosi kao jedan tekst u obliku: "Ulica Broj, Grad, Drzava" (isto kao u AutorDTO)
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

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte
        {
            get
            {
                return brojClanskeKarte;
            }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged("BrojClanskeKarte");
                }
            }
        }

        // Cuva se kao tekst jer TextBox vraca tekst: ako bi svojstvo bilo int, nevalidan unos
        // (npr. "abc" ili prazno polje) ne bi stigao do DTO-a i dugme Potvrdi bi ostalo aktivno
        private string godinaClanstva = "";
        public string GodinaClanstva
        {
            get
            {
                return godinaClanstva;
            }
            set
            {
                if (value != godinaClanstva)
                {
                    godinaClanstva = value;
                    OnPropertyChanged("GodinaClanstva");
                }
            }
        }

        private StatusPosetioca status;
        public StatusPosetioca Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        // Brojevi clanskih karata ostalih posetilaca, postavlja ih prozor za dodavanje/izmenu
        // da bi se proverila jedinstvenost broja clanske karte
        public List<string> ZauzetiBrojeviKarata { get; set; } = new List<string>();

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
                else if (columnName == "BrojClanskeKarte")
                {
                    if (string.IsNullOrWhiteSpace(BrojClanskeKarte))
                        return "Broj clanske karte je obavezan.";
                    if (IsBrojKarteZauzet())
                        return "Posetilac sa ovim brojem clanske karte vec postoji.";
                }
                else if (columnName == "GodinaClanstva")
                {
                    if (string.IsNullOrWhiteSpace(GodinaClanstva))
                        return "Godina clanstva je obavezna.";
                    if (!int.TryParse(GodinaClanstva, out int godina) || godina <= 0)
                        return "Godina clanstva mora biti pozitivan ceo broj.";
                }
                return string.Empty;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Ime", "Prezime", "DatumRodjenja", "Adresa", "Telefon", "Email", "BrojClanskeKarte", "GodinaClanstva"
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

        private bool IsBrojKarteZauzet()
        {
            foreach (string zauzet in ZauzetiBrojeviKarata)
            {
                if (string.Equals(zauzet.Trim(), BrojClanskeKarte.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Adresa je ispravna ako ima tri dela odvojena zarezom (isto kao u AutorDTO)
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

        // Id se prenosi da bi izmena znala koji posetilac se menja.
        // Prosecna ocena, kupovine i lista zelja se ne prenose jer ih PosetilacDAO.Update ne menja.
        public Posetilac ToPosetilac()
        {
            Posetilac posetilac = new Posetilac(ime.Trim(), prezime.Trim(), datumRodjenja ?? DateTime.MinValue, adresaId,
                                                telefon.Trim(), email.Trim(), brojClanskeKarte.Trim(),
                                                int.Parse(godinaClanstva), status);
            posetilac.Id = Id;
            return posetilac;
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

        public PosetilacDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PosetilacDTO(Posetilac posetilac)
        {
            Id = posetilac.Id;
            ime = posetilac.Ime;
            prezime = posetilac.Prezime;
            datumRodjenja = posetilac.DatumRodjenja;
            adresaId = posetilac.AdresaId;
            telefon = posetilac.Telefon;
            email = posetilac.Email;
            brojClanskeKarte = posetilac.BrojClanskeKarte;
            godinaClanstva = posetilac.GodinaClanstva.ToString();
            status = posetilac.Status;
        }

        public PosetilacDTO(Posetilac posetilac, Adresa? adresaPosetioca) : this(posetilac)
        {
            if (adresaPosetioca != null)
            {
                adresa = $"{adresaPosetioca.Ulica} {adresaPosetioca.Broj}, {adresaPosetioca.Grad}, {adresaPosetioca.Drzava}";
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
