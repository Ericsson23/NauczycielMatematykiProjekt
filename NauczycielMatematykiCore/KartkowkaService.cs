using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    // Laczy okno (Forms) z generatorami. Okno wola tylko te klase,
    // a ona sama wybiera odpowiedni generator na podstawie dzialu.
    public class KartkowkaService
    {
        private const int MinZadan = 1;
        private const int MaxZadan = 20;

        public List<Zadanie> UtworzKartkowke(Dzial dzial, int liczbaZadan)
        {
            // Sprawdzamy, czy liczba zadan jest od 1 do 20
            if (liczbaZadan < MinZadan || liczbaZadan > MaxZadan)
            {
                throw new ArgumentOutOfRangeException(
                    "liczbaZadan",
                    "Liczba zadań musi być od " + MinZadan + " do " + MaxZadan + ".");
            }

            // Wybieramy generator na podstawie dzialu
            IGeneratorZadan generator;

            switch (dzial)
            {
                case Dzial.Ulamki:
                    generator = new GeneratorUlamkow();
                    break;
                case Dzial.RownaniaKwadratowe:
                    generator = new GeneratorRownanKwadratowych();
                    break;
                case Dzial.FunkcjeLiniowe:
                    generator = new GeneratorFunkcjiLiniowych();
                    break;
                default:
                    throw new ArgumentException("Nieznany dział: " + dzial);
            }

            return generator.Generuj(liczbaZadan);
        }
    }
}