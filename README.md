# OISISI-projekat – Informacioni sistem uprave sajma knjiga

## Podela posla

### Veljko Vranić
- Zajednička infrastruktura: `ISerializable`, `Serializer`, `FileStorage`
- Autor: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Knjiga: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Adresa: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Veza Autor–Knjiga (`AutorKnjiga`)
- Glavni meni (`MainConsoleView`)
- Observer (`IObserver`, `Subject`) i kontroleri za Autora i Knjigu
- WPF projekat i glavni prozor (`MainWindow`)
- Toolbar
- Autor: DTO, prikaz u tabeli, dodavanje, izmena, brisanje
- Knjiga: DTO, prikaz u tabeli, brisanje

### Pavle Ristić
- Posetilac: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Kupovina: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Izdavac: model, serijalizacija, DAO, konzolni meni (dodavanje, izmena, brisanje, prikaz)
- Povezivanje novih konzolnih menija sa glavnim menijem (`MainConsoleView`)
- Menu Bar (File, Edit, Help sa ikonicama; New/Edit/Delete koriste iste akcije kao Toolbar)
- Status Bar (naziv aplikacije, naziv otvorenog taba, datum i vreme)
- Posetilac: kontroler (`PosetilacController`), Observer u `PosetilacDAO`, DTO, prikaz u tabeli, dodavanje, izmena, brisanje
- Knjiga: dodavanje i izmena (validacija u `KnjigaDTO`, nove metode u `KnjigaController`)
- Zajednička lista adresa u `AdresaDAO` (autori i posetioci ne prepisuju jedni drugima adrese)
