using System.Collections.Generic;

namespace NauczycielMatematykiCore
{
    /// <summary>
    /// Kontrakt dla wszystkich generatorow zadan (ulamki, rownania, funkcje...).
    /// NIE ZMIENIAC bez uzgodnienia ze Scrum Masterem.
    /// </summary>
    public interface IGeneratorZadan
    {
        /// <summary>Zwraca liste dokladnie <paramref name="ile"/> zadan.</summary>
        List<Zadanie> Generuj(int ile);
    }
}
