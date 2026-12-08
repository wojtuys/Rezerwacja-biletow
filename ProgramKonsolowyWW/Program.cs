using System;

namespace ProgramKonsolowyWW
{
    class Program
    {
        static void Main(string[] args)
        {
            SystemRezerwacji system = new SystemRezerwacji();
            string plik = "dane_rezerwacji.txt";
            bool programDziala = true;

            while (programDziala == true)
            {
                Console.WriteLine("\n--- menu rezerwacji ---");
                Console.WriteLine("1. dodaj wydarzenie");
                Console.WriteLine("2. wyswietl wydarzenia");
                Console.WriteLine("3. zarezerwuj miejsca");
                Console.WriteLine("4. anuluj rezerwacje");
                Console.WriteLine("5. zapisz do pliku");
                Console.WriteLine("6. wczytaj z pliku");
                Console.WriteLine("7. wyjscie");
                Console.Write("wybierz opcje 1-7: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    Console.Write("podaj nazwe: ");
                    string nazwa = Console.ReadLine();

                    Console.Write("podaj date (dzien-miesiac-rok): ");
                    string data = Console.ReadLine();

                    Console.Write("Podaj liczbe miejsc: ");
                    string miejscaTekst = Console.ReadLine();

                    if (int.TryParse(miejscaTekst, out int miejsca) && miejsca > 0)
                    {
                        Wydarzenie noweWydarzenie = new Wydarzenie(nazwa, data, miejsca, 0);
                        system.DodajWydarzenie(noweWydarzenie);
                    }
                    else
                    {
                        Console.WriteLine("Error: wpisano nieprawidlowa liczbe miejsc");
                    }
                }
                else if (wybor == "2")
                {
                    system.WyswietlWydarzenia();
                }
                else if (wybor == "3")
                {
                    Console.Write("podaj nazwe wydarzenia: ");
                    string nazwa = Console.ReadLine();
                    Wydarzenie w = system.ZnajdzWydarzenie(nazwa);

                    if (w != null)
                    {
                        Console.Write("ile miejsc zarezerwowac? ");
                        string liczbaTekst = Console.ReadLine();
                        if (int.TryParse(liczbaTekst, out int liczba))
                        {
                            w.Rezerwacje(liczba);
                        }
                        else
                        {
                            Console.WriteLine("Error: niepoprawna liczba");
                        }
                    }
                    else
                    {
                        Console.WriteLine("nie ma takiego wydarzenia");
                    }
                }
                else if (wybor == "4")
                {
                    Console.Write("podaj nazwe wydarzenia: ");
                    string nazwa = Console.ReadLine();
                    Wydarzenie w = system.ZnajdzWydarzenie(nazwa);

                    if (w != null)
                    {
                        Console.Write("ile miejsc anulowac? ");
                        string liczbaTekst = Console.ReadLine();
                        if (int.TryParse(liczbaTekst, out int liczba))
                        {
                            w.AnulowanieRezerwacji(liczba);
                        }
                        else
                        {
                            Console.WriteLine("Eror: niepoprawna liczba");
                        }
                    }
                    else
                    {
                        Console.WriteLine("nie ma takiego wydarzenia.");
                    }
                }
                else if (wybor == "5")
                {
                    system.ZapiszDoPliku(plik);
                }
                else if (wybor == "6")
                {
                    system.WczytajZPliku(plik);
                }
                else if (wybor == "7")
                {
                    programDziala = false;
                    Console.WriteLine("End");
                }
                else
                {
                    Console.WriteLine("niepoprawny wybor");
                }
            }
        }
    }
}