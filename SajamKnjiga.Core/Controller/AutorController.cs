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

        public void Add(Autor autor, Adresa adresa)
        {
            _adresaDao.Add(adresa);
            autor.AdresaId = adresa.Id;
            _autorDao.Add(autor);
        }

        public void Delete(int autorId)
        {
            _autorDao.Remove(autorId);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDao.AutorSubject.Subscribe(observer);
        }
    }
}