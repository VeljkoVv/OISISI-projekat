using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller
{
    // Po uzoru na VehicleController iz MVCExample (Vezbe 7) i AutorController
    public class PosetilacController
    {
        private readonly PosetilacDAO _posetilacDao;
        private readonly AdresaDAO _adresaDao;

        public PosetilacController()
        {
            _posetilacDao = new PosetilacDAO();
            _adresaDao = new AdresaDAO();
        }

        public List<Posetilac> GetAll()
        {
            return _posetilacDao.GetAll();
        }

        public Posetilac? GetById(int id)
        {
            return _posetilacDao.GetById(id);
        }

        public Adresa? GetAdresa(int adresaId)
        {
            return _adresaDao.GetById(adresaId);
        }

        // Brojevi clanskih karata svih posetilaca osim posetioca sa zadatim ID-em
        // (pri dodavanju se prosledjuje 0, pri izmeni ID posetioca koji se menja)
        public List<string> GetZauzetiBrojeviKarata(int osimPosetiocaId)
        {
            List<string> brojevi = new List<string>();
            foreach (Posetilac posetilac in _posetilacDao.GetAll())
            {
                if (posetilac.Id != osimPosetiocaId)
                {
                    brojevi.Add(posetilac.BrojClanskeKarte);
                }
            }
            return brojevi;
        }

        public void Add(Posetilac posetilac, Adresa adresa)
        {
            _adresaDao.Add(adresa);
            posetilac.AdresaId = adresa.Id;
            _posetilacDao.Add(posetilac);
        }

        public void Update(Posetilac posetilac, Adresa adresa)
        {
            Adresa? postojeca = _adresaDao.GetById(posetilac.AdresaId);
            if (postojeca == null)
            {
                // Posetilac nema ispravnu adresu, pa mu se dodaje nova
                _adresaDao.Add(adresa);
                posetilac.AdresaId = adresa.Id;
            }
            else if (!IsteAdrese(postojeca, adresa))
            {
                if (IsAdresaKoriscena(posetilac.AdresaId, posetilac.Id))
                {
                    // Adresu koristi i neko drugi (npr. uneta preko konzole),
                    // pa se ona ne menja, vec posetilac dobija novu adresu
                    _adresaDao.Add(adresa);
                    posetilac.AdresaId = adresa.Id;
                }
                else
                {
                    adresa.Id = posetilac.AdresaId;
                    _adresaDao.Update(adresa);
                }
            }
            _posetilacDao.Update(posetilac);
        }

        // Kupovine se uvek citaju iz datoteke (novi KupovinaDAO, kao u KnjigaController.HasKupovine),
        // da se ne bi radilo sa zastarelom listom ako je kupovinu u medjuvremenu sacuvao drugi DAO objekat
        public int GetBrojKupovina(int posetilacId)
        {
            return new KupovinaDAO().GetAll().FindAll(k => k.PosetilacId == posetilacId).Count;
        }

        // Kupovine pripadaju posetiocu, pa se brisu zajedno sa njim (isto kao u konzoli, KT1).
        // Adresa se brise samo ako je ne koristi niko drugi.
        public void Delete(int posetilacId)
        {
            Posetilac? posetilac = _posetilacDao.GetById(posetilacId);
            if (posetilac == null)
            {
                return;
            }
            new KupovinaDAO().RemoveByPosetilacId(posetilacId);
            _posetilacDao.Remove(posetilacId);
            if (!IsAdresaKoriscena(posetilac.AdresaId, posetilacId))
            {
                _adresaDao.Remove(posetilac.AdresaId);
            }
        }

        // Proverava da li adresu koristi neki drugi posetilac ili neki autor
        private bool IsAdresaKoriscena(int adresaId, int osimPosetiocaId)
        {
            bool koristiPosetilac = _posetilacDao.GetAll().Exists(p => p.AdresaId == adresaId && p.Id != osimPosetiocaId);
            bool koristiAutor = new AutorDAO().GetAll().Exists(a => a.AdresaId == adresaId);
            return koristiPosetilac || koristiAutor;
        }

        private bool IsteAdrese(Adresa prva, Adresa druga)
        {
            return prva.Ulica == druga.Ulica && prva.Broj == druga.Broj
                && prva.Grad == druga.Grad && prva.Drzava == druga.Drzava;
        }

        public void Subscribe(IObserver observer)
        {
            _posetilacDao.PosetilacSubject.Subscribe(observer);
        }
    }
}
