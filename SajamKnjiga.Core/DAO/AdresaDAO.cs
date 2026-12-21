using SajamKnjiga.Model;
using SajamKnjiga.Storage;

// Preuzeto iz CRUDExample (Vezbe 3)

namespace SajamKnjiga.DAO
{
    public class AdresaDAO
    {
        private readonly List<Adresa> _adrese;
        private readonly FileStorage<Adresa> _storage;

        // Adrese koriste i AutorController i PosetilacController, pa svi AdresaDAO objekti
        // dele istu listu u memoriji. Da svaki objekat ima svoju kopiju adrese.csv,
        // dva kontrolera bi mogla da dodele isti ID ili da prepisu adresu koju je sacuvao drugi.
        private static List<Adresa>? _zajednickeAdrese;

        public AdresaDAO()
        {
            _storage = new FileStorage<Adresa>("adrese.csv");
            if (_zajednickeAdrese == null)
            {
                _zajednickeAdrese = _storage.Load();
            }
            _adrese = _zajednickeAdrese;
        }

        private int GenerateId()
        {
            if (_adrese.Count == 0)
            {
                return 1;
            }
            return _adrese.Max(a => a.Id) + 1;
        }

        public List<Adresa> GetAll()
        {
            return _adrese;
        }

        public Adresa? GetById(int id)
        {
            return _adrese.Find(a => a.Id == id);
        }

        public Adresa Add(Adresa adresa)
        {
            adresa.Id = GenerateId();
            _adrese.Add(adresa);
            _storage.Save(_adrese);
            return adresa;
        }

        public Adresa? Update(Adresa adresa)
        {
            Adresa? stara = GetById(adresa.Id);
            if (stara == null)
            {
                return null;
            }

            stara.Ulica = adresa.Ulica;
            stara.Broj = adresa.Broj;
            stara.Grad = adresa.Grad;
            stara.Drzava = adresa.Drzava;

            _storage.Save(_adrese);
            return stara;
        }

        public Adresa? Remove(int id)
        {
            Adresa? adresa = GetById(id);
            if (adresa == null)
            {
                return null;
            }

            _adrese.Remove(adresa);
            _storage.Save(_adrese);
            return adresa;
        }
    }
}