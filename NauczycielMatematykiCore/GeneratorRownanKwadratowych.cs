using System;
using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    /// <summary>
    /// TODO: implementacja generatora (patrz opis zadania).
    /// Odpowiedzi MUSZA byc w ustalonym formacie: rownania "x1 = 2, x2 = 3" (jeden pierwiastek: "x = 2")
    /// </summary>
    public class GeneratorRownanKwadratowych : IGeneratorZadan
    {
        private readonly Random _rnd;

        public GeneratorRownanKwadratowych() : this(new Random()) { }

        // Drugi konstruktor przydaje sie w testach: new GeneratorRownanKwadratowych(new Random(1))
        public GeneratorRownanKwadratowych(Random rnd)
        {
            _rnd = rnd;
        }

        public List<Zadanie> Generuj(int ile)
        {
            throw new NotImplementedException();
        }
    }
}
