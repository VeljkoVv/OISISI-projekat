using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller
{
    // Preuzeto iz MVCExample (Vezbe 7)
    public class AutorController
    {
        private readonly AutorDAO _autorDao;
        private readonly AdresaDAO _adresaDao;

        public AutorController()
        {
            _autorDao = new AutorDAO();
            _adresaDao = new AdresaDAO();
        }

        public List<Autor> GetAll()
        {
            return _autorDao.GetAll();
        }

        public Autor? GetById(int id)
        {
            return _autorDao.GetById(id);
        }

        public Adresa? GetAdresa(int adresaId)
        {
            return _adresaDao.GetById(adresaId);
        }

        public void Add(Autor autor, Adresa adresa)
        {
            _adresaDao.Add(adresa);
            autor.AdresaId = adresa.Id;
            _autorDao.Add(autor);
        }

        public void Update(Autor autor, Adresa adresa)
        {
            adresa.Id = autor.AdresaId;
            if (_adresaDao.Update(adresa) == null)
            {
                _adresaDao.Add(adresa);
                autor.AdresaId = adresa.Id;
            }
            _autorDao.Update(autor);
        }

        public void Delete(int autorId)
        {
            Autor? autor = _autorDao.GetById(autorId);
            if (autor == null)
            {
                return;
            }
            _autorDao.Remove(autorId);
            _adresaDao.Remove(autor.AdresaId);
        }

        // Autor ne sme biti obrisan ako je sef nekog izdavaca
        public Izdavac? GetIzdavacJeSef(int autorId)
        {
            return new IzdavacDAO().GetAll().Find(i => i.SefId == autorId);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDao.AutorSubject.Subscribe(observer);
        }
    }
}