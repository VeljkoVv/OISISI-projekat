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

        public Knjiga? GetById(int id)
        {
            return _knjigaDao.GetById(id);
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDao.Add(knjiga);
        }

        public void Update(Knjiga knjiga)
        {
            _knjigaDao.Update(knjiga);
        }

        // ISBN-ovi svih knjiga osim knjige sa zadatim ID-em
        // (pri dodavanju se prosledjuje 0, pri izmeni ID knjige koja se menja)
        public List<string> GetZauzetiIsbn(int osimKnjigeId)
        {
            List<string> isbnovi = new List<string>();
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
            {
                if (knjiga.Id != osimKnjigeId)
                {
                    isbnovi.Add(knjiga.Isbn);
                }
            }
            return isbnovi;
        }

        // Izdavaci se nude za izbor pri dodavanju i izmeni knjige
        public List<Izdavac> GetIzdavaci()
        {
            return new IzdavacDAO().GetAll();
        }

        public void Delete(int knjigaId)
        {
            _knjigaDao.Remove(knjigaId);
        }

        // Knjiga ne sme biti obrisana ako postoji njena kupovina
        public bool HasKupovine(int knjigaId)
        {
            return new KupovinaDAO().GetAll().Exists(k => k.KnjigaId == knjigaId);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDao.KnjigaSubject.Subscribe(observer);
        }
    }
}