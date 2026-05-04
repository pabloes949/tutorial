namespace Basics;

using System.Text.RegularExpressions;

//dodawanie extension methods do wybranego typu
//klasa musi być oznaczona jako statyczna - a więc z polami i metodami statycznymi
//konwencja nazwy - TypExtensions - mówi jakiego rodzaju rozszerzenia tworzymy
public static class StringExtensions
{
    //extension methods w 1 parametrze mają słowo kluczowe this
    //pierwszy parametr this jest traktowany jako obiekt na którym metoda jest wywoływana
    //dzięki temu można daną metodę wywoływać bezpośrednio na instancji danego typu - w notacji kropkowej
    //metody muszą być publiczne - metody prywatne jako pomocnicze dla metod publicznych
    //wywołanie metody odbywa się bez podawania argumentów - this string value pozostaje implicit
    public static bool CzyPoprawnyIndeks(this string value)
    {
        return Regex.IsMatch(value, @"^s\d{5}$");
    }

    //extension method z dodatkowym parametrem
    //wywołanie metody będzie wymagało podania argumentu [0] int
    public static string Powiel(this string val, int num)
    {
        string final = "";
        for (int x = 0; x < num; x++) final += val;
        return final;
    }

    //extension method dla interfejsu
    //teraz można wywołać metodę na każdym typie kolekcji implementującym IEnumerable
    public static void Greet(this IEnumerable<string> names)
    {
        foreach (var name in names) Console.WriteLine($"Hello {name}!");
    }
}