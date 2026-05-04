namespace Linq;

public static class MyExtensions
{
    //szablon do tworzenia extension methods
    //jako argument podajemy this nazwa_interfejsu
    //dzięki temu dany interfejs jest rozszerzony o daną metodę
    //i można ją wywoływać bezpośrednio na instancjach klasy która implementuje dany interfejs
    public static void Hello<T>(this IEnumerable<T> source)
    {
        Console.WriteLine("Hello");
    }
}