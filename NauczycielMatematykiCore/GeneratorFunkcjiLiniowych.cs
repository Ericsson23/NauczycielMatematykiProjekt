using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    // Generator funkcji liniowych, np. "Znajdz miejsce zerowe funkcji y = 2x - 6"
    // Odpowiedz: "x = 3"
    //
    // Trik: najpierw losujemy a i miejsce zerowe x0, a b liczymy ze wzoru b = -a * x0.
    // Dzieki temu miejsce zerowe jest zawsze liczba calkowita.
    public class GeneratorFunkcjiLiniowych : IGeneratorZadan
    {
        private readonly Random _rnd;

        public GeneratorFunkcjiLiniowych() : this(new Random()) { }

        // Ten konstruktor jest do testow: new GeneratorFunkcjiLiniowych(new Random(1))
        public GeneratorFunkcjiLiniowych(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Zadanie> Generuj(int ile)
        {
            List<Zadanie> lista = new List<Zadanie>();

            for (int i = 0; i < ile; i++)
            {
                // a nie moze byc 0, bo wtedy to nie jest funkcja liniowa
                int a = 0;
                while (a == 0)
                {
                    a = _rnd.Next(-5, 6); // od -5 do 5
                }

                int x0 = _rnd.Next(-9, 10); // miejsce zerowe od -9 do 9
                int b = -a * x0;

                Zadanie zadanie = new Zadanie();
                zadanie.Tresc = "Znajdź miejsce zerowe funkcji y = " + ZapiszA(a) + ZapiszB(b);
                zadanie.Odpowiedz = "x = " + x0;

                lista.Add(zadanie);
            }

            return lista;
        }

        // Zapisuje czesc z x, np. "2x", "x", "-x", "-3x"
        private string ZapiszA(int a)
        {
            if (a == 1)
            {
                return "x";
            }
            if (a == -1)
            {
                return "-x";
            }
            return a + "x";
        }

        // Zapisuje wyraz wolny, np. " - 6", " + 4", a gdy b = 0, to nic
        private string ZapiszB(int b)
        {
            if (b == 0)
            {
                return "";
            }
            if (b > 0)
            {
                return " + " + b;
            }
            return " - " + (-b);
        }
    }
}