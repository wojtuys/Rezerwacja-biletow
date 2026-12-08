using System;
using System.Collections.Generic;
using System.IO;

namespace ProgramKonsolowyWW
{
    public class Wydarzenie
    {
        public string Nazwa { get; set; }
        public string Data { get; set; }
        public int LiczbaMiejsc { get; set; }
        public int LiczbaZar { get; set; }

        public Wydarzenie(string nazwa, string data, int liczbaMiejsc, int liczbaZar)
        {
            Nazwa = nazwa;
            Data = data;
            LiczbaMiejsc = liczbaMiejsc;
            LiczbaZar = liczbaZar;
        }

        public void Rezerwacje(int liczba)
        {
            if (liczba <= 0)
            {
                Console.WriteLine("liczba miejsc musi byc wieksza niz zero");
            }
            else if (liczba <= WolneMiejsca())
            {
                LiczbaZar = LiczbaZar + liczba;
                Console.WriteLine("zarezerwowano");
            }
            else
            {
                Console.WriteLine("nie ma tylu miejsc miejsc");
            }
        }

        public void AnulowanieRezerwacji(int liczba)
        {
            if (liczba <= 0)
            {
                Console.WriteLine("liczba miejsc musi byc wieksza niz zero");
            }
            else if (liczba <= LiczbaZar)
            {
                LiczbaZar = LiczbaZar - liczba;
                Console.WriteLine("anulowano rezerwacje");
            }
            else
            {
                Console.WriteLine("nie da sie anulowac wiecej miejsc niz zarezerwowano");
            }
        }

        public int WolneMiejsca()
        {
            return LiczbaMiejsc - LiczbaZar;
        }

        public string Informacje()
        {
            return "wydarzenie: " + Nazwa + " | data: " + Data +
                   " | miejsca ogółem: " + LiczbaMiejsc +
                   " | zarezerwowane: " + LiczbaZar +
                   " | wolne: " + WolneMiejsca();
        }
    }

    public class SystemRezerwacji
    {
        private List<Wydarzenie> wydarzenia = new List<Wydarzenie>();

        public void DodajWydarzenie(Wydarzenie wydarzenie)
        {
            wydarzenia.Add(wydarzenie);
            Console.WriteLine("dodano wydarzenie");
        }

        public void WyswietlWydarzenia()
        {
            if (wydarzenia.Count == 0)
            {
                Console.WriteLine("brak wydarzen");
            }
            else
            {
                for (int i = 0; i < wydarzenia.Count; i++)
                {
                    Console.WriteLine(wydarzenia[i].Informacje());
                }
            }
        }

        public Wydarzenie ZnajdzWydarzenie(string nazwa)
        {
            foreach (Wydarzenie w in wydarzenia)
            {
                if (w.Nazwa.ToLower() == nazwa.ToLower())
                {
                    return w;
                }
            }
            return null;
        }

        public void ZapiszDoPliku(string nazwaPliku)
        {
            try
            {
                List<string> linie = new List<string>();
                foreach (Wydarzenie w in wydarzenia)
                {
                    string linia = w.Nazwa + ";" + w.Data + ";" + w.LiczbaMiejsc + ";" + w.LiczbaZar;
                    linie.Add(linia);
                }

                File.WriteAllLines(nazwaPliku, linie);
                Console.WriteLine("zapisano dane do pliku");
            }
            catch
            {
                Console.WriteLine("error przy wpisywaniu do pliku");
            }
        }

        public void WczytajZPliku(string nazwaPliku)
        {
            if (File.Exists(nazwaPliku) == false)
            {
                Console.WriteLine("nie ma takiego pliku");
                return;
            }

            try
            {
                wydarzenia.Clear();
                string[] linie = File.ReadAllLines(nazwaPliku);

                foreach (string linia in linie)
                {
                    string[] czesci = linia.Split(';');

                    string nazwa = czesci[0];
                    string data = czesci[1];
                    int liczbaMiejsc = int.Parse(czesci[2]);
                    int liczbaZar = int.Parse(czesci[3]);

                    Wydarzenie nowe = new Wydarzenie(nazwa, data, liczbaMiejsc, liczbaZar);
                    wydarzenia.Add(nowe);
                }
                Console.WriteLine("wczytano dane z pliku");
            }
            catch
            {
                Console.WriteLine("error wczytywania danych z pliku");
            }
        }
    }
}