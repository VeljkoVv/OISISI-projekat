using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller
{
    // Preuzeto iz MVCExample (Vezbe 7)
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDao;

        public KnjigaController()
        {
            _knjigaDao = new KnjigaDAO();
        }

        public List<Knjiga> GetAll()
        {
            return _knjigaDao.GetAll();
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDao.Add(knjiga);
        }

        public void Delete(int knjigaId)
        {
            _knjigaDao.Remove(knjigaId);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDao.KnjigaSubject.Subscribe(observer);
        }
    }
}