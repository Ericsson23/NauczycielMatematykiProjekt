using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    // Generator rownan kwadratowych, np. "x² - 5x + 6 = 0"
    // Odpowiedz: "x1 = 2, x2 = 3" (gdy pierwiastek jest jeden: "x = 2")
    //
    // Trik: najpierw losujemy pierwiastki, a dopiero potem budujemy rownanie.
    // Dzieki temu pierwiastki zawsze sa calkowite i nie musimy liczyc delty.
    // Rownanie ma postac x² + bx + c = 0, gdzie b = -(x1 + x2), a c = x1 * x2
    public class GeneratorRownanKwadratowych : IGeneratorZadan
    {
        private readonly Random _rnd;

        public GeneratorRownanKwadratowych() : this(new Random()) { }

        // Ten konstruktor jest do testow: new GeneratorRownanKwadratowych(new Random(1))
        public GeneratorRownanKwadratowych(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Zadanie> Generuj(int ile)
        {
            List<Zadanie> lista = new List<Zadanie>();

            for (int i = 0; i < ile; i++)
            {
                // Losujemy dwa pierwiastki od -9 do 9
                int a = _rnd.Next(-9, 10);
                int b = _rnd.Next(-9, 10);

                // Zeby odpowiedz byla zawsze w tej samej kolejnosci,
                // x1 to mniejszy pierwiastek, a x2 wiekszy
                int x1 = Math.Min(a, b);
                int x2 = Math.Max(a, b);

                // Wspolczynniki rownania x² + bx + c = 0
                int wspB = -(x1 + x2);
                int wspC = x1 * x2;

                Zadanie zadanie = new Zadanie();
                zadanie.Tresc = "x²" + ZapiszX(wspB) + ZapiszLiczbe(wspC) + " = 0";

                if (x1 == x2)
                {
                    zadanie.Odpowiedz = "x = " + x1;
                }
                else
                {
                    zadanie.Odpowiedz = "x1 = " + x1 + ", x2 = " + x2;
                }

                lista.Add(zadanie);
            }

            return lista;
        }

        // Zapisuje skladnik z x, np. " - 5x", " + x", a gdy wspolczynnik to 0, to nic
        private string ZapiszX(int wspolczynnik)
        {
            if (wspolczynnik == 0)
            {
                return "";
            }
            if (wspolczynnik == 1)
            {
                return " + x";
            }
            if (wspolczynnik == -1)
            {
                return " - x";
            }
            if (wspolczynnik > 0)
            {
                return " + " + wspolczynnik + "x";
            }
            return " - " + (-wspolczynnik) + "x";
        }

        // Zapisuje zwykla liczbe na koncu, np. " + 6" albo " - 4", a gdy to 0, to nic
        private string ZapiszLiczbe(int liczba)
        {
            if (liczba == 0)
            {
                return "";
            }
            if (liczba > 0)
            {
                return " + " + liczba;
            }
            return " - " + (-liczba);
        }
    }
}