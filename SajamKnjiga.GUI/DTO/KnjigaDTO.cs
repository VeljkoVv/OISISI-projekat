using System.ComponentModel;
using System.Globalization;
using SajamKnjiga.Model;

namespace SajamKnjiga.GUI.DTO
{
    // Preuzeto iz MVCExample (Vezbe 7)
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string isbn = "";
        public string Isbn
        {
            get
            {
                return isbn;
            }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("Isbn");
                }
            }
        }

        private string naziv = "";
        public string Naziv
        {
            get
            {
                return naziv;
            }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private string zanr = "";
        public string Zanr
        {
            get
            {
                return zanr;
            }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get
            {
                return godinaIzdanja;
            }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private decimal cena;
        public decimal Cena
        {
            get
            {
                return cena;
            }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int brojStrana;
        public int BrojStrana
        {
            get
            {
                return brojStrana;
            }
            set
            {
                if (value != brojStrana)
                {
                    brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        private int izdavacId;
        public int IzdavacId
        {
            get
            {
                return izdavacId;
            }
            set
            {
                if (value != izdavacId)
                {
                    izdavacId = value;
                    OnPropertyChanged("IzdavacId");
                }
            }
        }

        // Polja za unos brojeva u formi (AddKnjiga, EditKnjiga). Cuvaju se kao tekst jer TextBox
        // vraca tekst: ako bi forma bila vezana direktno za int/decimal, nevalidan unos
        // (npr. "abc" ili prazno polje) ne bi stigao do DTO-a i dugme Potvrdi bi ostalo aktivno.
        // Kada je tekst ispravan broj, upisuje se i u GodinaIzdanja, Cena, odnosno BrojStrana.
        private string godinaIzdanjaTekst = "";
        public string GodinaIzdanjaTekst
        {
            get
            {
                return godinaIzdanjaTekst;
            }
            set
            {
                if (value != godinaIzdanjaTekst)
                {
                    godinaIzdanjaTekst = value;
                    if (int.TryParse(value, out int godina))
                    {
                        GodinaIzdanja = godina;
                    }
                    OnPropertyChanged("GodinaIzdanjaTekst");
                }
            }
        }

        private string cenaTekst = "";
        public string CenaTekst
        {
            get
            {
                return cenaTekst;
            }
            set
            {
                if (value != cenaTekst)
                {
                    cenaTekst = value;
                    if (TryParseCena(value, out decimal novaCena))
                    {
                        Cena = novaCena;
                    }
                    OnPropertyChanged("CenaTekst");
                }
            }
        }

        private string brojStranaTekst = "";
        public string BrojStranaTekst
        {
            get
            {
                return brojStranaTekst;
            }
            set
            {
                if (value != brojStranaTekst)
                {
                    brojStranaTekst = value;
                    if (int.TryParse(value, out int strane))
                    {
                        BrojStrana = strane;
                    }
                    OnPropertyChanged("BrojStranaTekst");
                }
            }
        }

        // Podaci potrebni za validaciju, postavlja ih prozor za dodavanje/izmenu knjige:
        // ISBN-ovi ostalih knjiga (jedinstvenost) i ID-evi postojecih izdavaca
        public List<string> ZauzetiIsbn { get; set; } = new List<string>();
        public List<int> PostojeciIzdavaci { get; set; } = new List<int>();

        public string Error => string.Empty;

        // Po uzoru na VehicleDTO iz ValidationExample (Vezbe 8)
        public string this[string columnName]
        {
            get
            {
                if (columnName == "Isbn")
                {
                    if (string.IsNullOrWhiteSpace(Isbn))
                        return "ISBN je obavezan.";
                    if (IsIsbnZauzet())
                        return "Knjiga sa ovim ISBN-om vec postoji.";
                }
                else if (columnName == "Naziv")
                {
                    if (string.IsNullOrWhiteSpace(Naziv))
                        return "Naziv je obavezan.";
                }
                else if (columnName == "Zanr")
                {
                    if (string.IsNullOrWhiteSpace(Zanr))
                        return "Zanr je obavezan.";
                }
                else if (columnName == "GodinaIzdanjaTekst")
                {
                    if (string.IsNullOrWhiteSpace(GodinaIzdanjaTekst))
                        return "Godina izdanja je obavezna.";
                    if (!int.TryParse(GodinaIzdanjaTekst, out int godina) || godina <= 0)
                        return "Godina izdanja mora biti pozitivan ceo broj.";
                    if (godina > DateTime.Today.Year)
                        return "Godina izdanja ne moze biti u buducnosti.";
                }
                else if (columnName == "CenaTekst")
                {
                    if (string.IsNullOrWhiteSpace(CenaTekst))
                        return "Cena je obavezna.";
                    if (!TryParseCena(CenaTekst, out decimal novaCena) || novaCena <= 0)
                        return "Cena mora biti pozitivan broj.";
                }
                else if (columnName == "BrojStranaTekst")
                {
                    if (string.IsNullOrWhiteSpace(BrojStranaTekst))
                        return "Broj strana je obavezan.";
                    if (!int.TryParse(BrojStranaTekst, out int strane) || strane <= 0)
                        return "Broj strana mora biti pozitivan ceo broj.";
                }
                else if (columnName == "IzdavacId")
                {
                    if (!PostojeciIzdavaci.Contains(IzdavacId))
                        return "Izaberite izdavaca.";
                }
                return string.Empty;
            }
        }

        private readonly string[] _validatedProperties =
        {
            "Isbn", "Naziv", "Zanr", "GodinaIzdanjaTekst", "CenaTekst", "BrojStranaTekst", "IzdavacId"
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

        private bool IsIsbnZauzet()
        {
            foreach (string zauzet in ZauzetiIsbn)
            {
                if (string.Equals(zauzet.Trim(), Isbn.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Prihvata i decimalni zarez i decimalnu tacku, kao ConsoleViewUtils.SafeInputDecimal (KT1)
        private static bool TryParseCena(string tekst, out decimal vrednost)
        {
            return decimal.TryParse(tekst.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out vrednost);
        }

        // Id se prenosi u model da bi izmena knjige menjala postojecu knjigu.
        // Pri dodavanju KnjigaDAO.Add svakako dodeljuje novi Id.
        public Knjiga ToKnjiga()
        {
            Knjiga knjiga = new Knjiga(isbn.Trim(), naziv.Trim(), zanr.Trim(), godinaIzdanja, cena, brojStrana, izdavacId);
            knjiga.Id = Id;
            return knjiga;
        }

        public KnjigaDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            isbn = knjiga.Isbn;
            naziv = knjiga.Naziv;
            zanr = knjiga.Zanr;
            godinaIzdanja = knjiga.GodinaIzdanja;
            cena = knjiga.Cena;
            brojStrana = knjiga.BrojStrana;
            izdavacId = knjiga.IzdavacId;
            godinaIzdanjaTekst = knjiga.GodinaIzdanja.ToString();
            cenaTekst = knjiga.Cena.ToString(CultureInfo.InvariantCulture);
            brojStranaTekst = knjiga.BrojStrana.ToString();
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