namespace OrderManagementTutorial;

/* klasa static nie może być abstract | sealed
 * ona jest implicit abstract + sealed - łączy ich cechy
 * klasa statyczna blokuje tworzenie instancji
 * klasa statyczna nie może być dziedziczona
 * klasa statyczna to klasa narzędziowa
 * klasa statyczna może zawierać tylko pola i metody statyczne
 */
public static class MoneyFormatter
{
    public static string FormatPln(decimal value)
    {
        return $"{value:0.00} PLN";
    }

    /* konstruktor klasy statycznej
       * modyfikatory public/protected/private - niedozwolone przy konstruktorze statycznym
         * Access modifier is not allowed for static constructor
       * konstruktor w klasie statycznej nie służy do tworzenia instancji - dlatego modyfikatory są nielegalne
       * konstruktor jest wywoływany automatycznie 1 raz - przy załadowaniu klasy
       * czyli wywołuje instrukcje zawarte w konstruktorze raz - np. inicjalizacja pól statycznych w klasie
     */
    static MoneyFormatter()
    {
        //inicjalizacja pól
    }
}