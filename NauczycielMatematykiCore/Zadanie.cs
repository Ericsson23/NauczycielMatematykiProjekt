namespace NauczycielMatematykiCore
{
    /// <summary>
    /// Wspolny format jednego zadania. Kazdy generator zwraca liste takich obiektow.
    /// NIE ZMIENIAC bez uzgodnienia ze Scrum Masterem.
    /// </summary>
    public class Zadanie
    {
        /// <summary>Tresc zadania, np. "x² - 5x + 6 = 0".</summary>
        public string Tresc { get; set; }

        /// <summary>Poprawna odpowiedz do klucza, np. "x1 = 2, x2 = 3".</summary>
        public string Odpowiedz { get; set; }
    }
}
