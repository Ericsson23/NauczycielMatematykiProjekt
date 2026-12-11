using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    /// <summary>
    /// TODO: implementacja generatora (patrz opis zadania).
    /// Odpowiedzi MUSZA byc w ustalonym formacie: funkcje liniowe "x = 3"
    /// </summary>
    public class GeneratorFunkcjiLiniowych : IGeneratorZadan
    {
        private readonly Random _rnd;

        public GeneratorFunkcjiLiniowych() : this(new Random()) { }

        // Drugi konstruktor przydaje sie w testach: new GeneratorFunkcjiLiniowych(new Random(1))
        public GeneratorFunkcjiLiniowych(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Zadanie> Generuj(int ile)
        {
            throw new NotImplementedException();
        }
    }
}
