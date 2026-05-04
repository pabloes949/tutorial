namespace OrderManagementTutorial;

/* klasa generyczna
 * typ T definiujemy przy tworzeniu instancji klasy generycznej
 * czyli T jest związane z instancją klasy
 * każda metoda obiektowa korzysta z T klasy
 * GenericRepository<Product>
 * GenericRepository<Order>
 * GenericRepository<string>
 */
public class GenericRepository<T>
{
    private readonly List<T> _items = new List<T>();

    //zadeklarowaliśmy _items jako kolekcję elementów typu T
    //teraz do kolekcji dodajemy taki element typu T
    public void Add(T item) //dlatego argument również jest typu T
    {
        _items.Add(item);
    }

    //usuwamy z kolekcji element typu T
    public void Remove(T item) //dlatego argument również jest typu T
    {
        _items.Remove(item);
    }

    public List<T> GetAll()
    {
        //zwracamy kopię listy, żeby kod z zewnątrz nie modyfikował wewnętrznej listy
        return new List<T>(_items);
    }

    //metoda używa Func<T, string>
    //przekazujemy do funkcji element typu T z kolekcji
    //oczekujemy że funkcja zwróci wartość typu string po przetworzeniu elementu
    public void PrintAll(Func<T, string> formatter)
    {
        foreach (T item in _items)
            Console.WriteLine(formatter(item));
    }
    
    //metoda obiektowa może mieć własny typ generyczny
    //wtedy należy go zdefiniować przy wywołaniu metody
    public void PrintOtherValue<U>(U value)
    {
        Console.WriteLine($"U metody: {value}");
    }
    
}

//klasa statyczna generyczna
//metody statyczne tej klasy mogą odwoływać się do typu generycznego klasy
//wówczas wywołanie metody wymaga podania klasy z określeniem typu T
//ale metody statyczne mogą mieć też swój typ generyczny
//wówczas wywołanie metody wymaga określenia typu przy metodzie
public static class GenericHelper<T> where T : IComparable<T>
{
    //używa T z klasy GenericHelper<T>
    //rzadsze - zasadniczo w klasie statycznej typ podajemy dla każdej metody
    public static T Max(T a, T b) 
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }

    //ma własny typ generyczny U, niezależny od T klasy
    public static U Min<U>(U a, U b) where U : IComparable<U>
    {
        return a.CompareTo(b) <= 0 ? a : b;
    }
}