using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace Katalog_okazow
{
    public class Magazyn
    {
        public List<Okaz> Okazy { get; set; } = [];

        public Okaz DodajOkaz()
        {
            Console.WriteLine("Podaj nazwę: ");
            string nazwa = Console.ReadLine();
            Console.WriteLine("Podaj długość : ");
            int wymiarDlugosc = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj szerokość: ");
            int wymiarSzerokosc = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj cenę: ");
            double cena = double.Parse(Console.ReadLine());
            Console.WriteLine("Wprowadź erę okazu: ");
            string era = Console.ReadLine();
            Console.WriteLine("Wprowadz pochodzenie okazu: ");
            string pochodzenie = Console.ReadLine();
            bool dostepnosc = true;
            Console.WriteLine("Czy okaz jest na stanie magazynowym? tak/nie");
            string decyzja = Console.ReadLine();
            if (decyzja == "tak")
            {
                dostepnosc = true;

            }
            else if (decyzja == "nie")
            {
                dostepnosc = false;
            }
            Okaz okaz = new Okaz(nazwa, wymiarDlugosc, wymiarSzerokosc, cena, era, pochodzenie, dostepnosc);

            Okazy.Add(okaz);



            return okaz;

        }


        public List<Okaz> WyswietlOkaz()
        {
            Console.WriteLine("=====LISTA OKAZÓW======");
            for (int i = 0; i < Okazy.Count; i++)
            {

                Console.WriteLine($"Okaz nr. {i + 1}");
                Console.WriteLine($"Nazwa: {Okazy[i].Nazwa}");
                Console.WriteLine($"Długość: {Okazy[i].WymiarDlugosc}");
                Console.WriteLine($"Szerokość: {Okazy[i].WymiarSzerokosc}");
                Console.WriteLine($"Cena: {Okazy[i].Cena}");
                Console.WriteLine($"Era: {Okazy[i].Era}");
                Console.WriteLine($"Pochdzenie: {Okazy[i].Pochodzenie}");
                Console.WriteLine($"W magazynie: {(Okazy[i].Dostepnosc ? "tak" : "nie")}");
                Console.WriteLine();

            }
            
            return Okazy;
        }

        public List<Okaz> UsunOkaz()
        {
            Console.WriteLine("Wybierz z listy okaz, który chcesz usunąć (wprowadź odpowiedni numer): ");
            int i = Wejscie.WczytajLiczbe("Podaj numer okazu do usunięcia: ", 1, Okazy.Count);
            Okaz wybor = Okazy[i - 1];

            Okazy.RemoveAt(i - 1);

            return Okazy;
        }

        public void ZapiszStan()
        {
            string zapisz = "";
            foreach (Okaz o in Okazy)
            {
                zapisz += $"{o.Nazwa};" +
                    $"{o.WymiarDlugosc};" +
                    $"{o.WymiarSzerokosc};" +
                    $"{o.Cena:F2};{o.Era};" +
                    $"{o.Pochodzenie};" +
                    $"{o.Dostepnosc}\n";
                    

            }
            File.WriteAllText("Katalog_okazów.txt", zapisz);



        }

        public void WczytajStan()
        {
            Okazy.Clear();
            if (File.Exists("Katalog_okazów.txt"))
            {
                foreach (string l in File.ReadAllLines("Katalog_okazów.txt"))
                {
                    string[] d = l.Split(';'); string nazwa = d[0];
                    int wymiarDlugosc = int.Parse(d[1]);
                    int wymiarSzerokosc = int.Parse(d[2]);
                    double cena = double.Parse(d[3]);
                    string era = d[4];
                    string pochodzenie = d[5];
                    bool dostepnosc = bool.Parse(d[6]);
                    Okaz okaz = new Okaz(nazwa, wymiarDlugosc, wymiarSzerokosc, cena, era, pochodzenie, dostepnosc);
                    Okazy.Add(okaz);
                }
            }
                  
                
                 
                    

            
        }

        //Klasa pomocnicza
        public static class Wejscie
        {
            public static int WczytajLiczbe(string pytanie, int min, int max)
            {
                while (true)
                {
                    Console.Write(pytanie);
                    string tekst = Console.ReadLine() ?? "";
                    if (int.TryParse(tekst, out int Liczba) && Liczba >= min && Liczba <= max)
                        return Liczba;

                    Console.WriteLine($"Podaj liczbę od {min} do {max}.");
                }
            }
        }


    }
}
//Umieszczam plik png z rozpiską jak do tego podszedłem