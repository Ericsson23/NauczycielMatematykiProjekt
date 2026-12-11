using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    // Generator zadan z ulamkow, np. "1/2 + 1/3 = ?"
    // Odpowiedz jest zawsze skrocona, np. "5/6". Liczba calkowita to np. "2".
    public class GeneratorUlamkow : IGeneratorZadan
    {
        private readonly Random _rnd;

        public GeneratorUlamkow() : this(new Random()) { }

        // Ten konstruktor jest do testow: new GeneratorUlamkow(new Random(1))
        public GeneratorUlamkow(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Zadanie> Generuj(int ile)
        {
            List<Zadanie> lista = new List<Zadanie>();

            for (int i = 0; i < ile; i++)
            {
                // Pierwszy ulamek: a/b, drugi ulamek: c/d
                int a = _rnd.Next(1, 10); // licznik od 1 do 9
                int b = _rnd.Next(2, 10); // mianownik od 2 do 9
                int c = _rnd.Next(1, 10);
                int d = _rnd.Next(2, 10);

                // Losujemy dzialanie: 0 = dodawanie, 1 = odejmowanie, 2 = mnozenie
                int dzialanie = _rnd.Next(3);

                string znak;
                int licznik;
                int mianownik;

                if (dzialanie == 0)
                {
                    znak = "+";
                    licznik = a * d + c * b;
                    mianownik = b * d;
                }
                else if (dzialanie == 1)
                {
                    znak = "-";
                    licznik = a * d - c * b;
                    mianownik = b * d;
                }
                else
                {
                    znak = "×";
                    licznik = a * c;
                    mianownik = b * d;
                }

                // Skracamy wynik (dzielimy licznik i mianownik przez NWD)
                int nwd = NWD(licznik, mianownik);
                licznik = licznik / nwd;
                mianownik = mianownik / nwd;

                Zadanie zadanie = new Zadanie();
                zadanie.Tresc = a + "/" + b + " " + znak + " " + c + "/" + d + " = ?";

                if (mianownik == 1)
                {
                    zadanie.Odpowiedz = licznik.ToString(); // np. "2" zamiast "2/1"
                }
                else
                {
                    zadanie.Odpowiedz = licznik + "/" + mianownik;
                }

                lista.Add(zadanie);
            }

            return lista;
        }

        // Najwiekszy wspolny dzielnik (algorytm Euklidesa)
        private int NWD(int x, int y)
        {
            x = Math.Abs(x);
            y = Math.Abs(y);

            while (y != 0)
            {
                int reszta = x % y;
                x = y;
                y = reszta;
            }

            return x;
        }
    }
}
