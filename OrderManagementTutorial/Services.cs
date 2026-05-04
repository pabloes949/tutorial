namespace OrderManagementTutorial;

//klasa implementuje interfejs przez dwukropek
//tak samo składniowo jak dziedziczenie
//istotna kolejność - najpierw dziedziczona klasa, potem po przecinku implementowane interfejsy
//klasa może dziedziczyć jedną klasę - ale implementować wiele interfejsów
//klasa implementuje interfejs IOrderService - który implementuje interfejs IBase
//klasa musi więc zaimplementować wszystkie metody abstrakcyjne z: IOrderService, IBase, IPrintable 
public class OrderService : IOrderService, IPrintable 
{
    //implementacja property ServiceName
    public string ServiceName
    {
        get => "Default Order Service";
    }

    private readonly List<Order> _orders = new();

    //implementacja metody z IBase<Order>
    public void Add(Order item)
    {
        _orders.Add(item);
    }

    //implementacja metody z IBase<Order>
    public IEnumerable<Order> GetAll()
    {
        return _orders;
    }

    //implementacja metody z IBase<Order>
    public Order GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }
    
    //implementacja metody z IOrderService
    public void PlaceOrder(Order order)
    {
        Add(order);
        Console.WriteLine("Order placed");
    }

    /* Action i Func to tzw. delegaty - czyli typy reprezentujące metodę (referencja do metody)
     * można tworzyć zmienne typu Action | Func które przechowują lambdę (funkcję), którą następnie można wywołać jak funkcę/przekazać jako argument do metody
       * Action<string> log = (msg) => Console.WriteLine(msg);
     * analogia do interfejsów funkcyjnych Java - Function<T,R>, Consumer<T>, Supplier<T>
     * Action | Funct można zdefiniować jako zmienną, albo zdefiniować bezpośrednio jako argument w wywoływanej metodzie (sama lambda)
       * wtedy taka lambda jest wywoływana w ciele tej metody - działa jak funkcja callback
     * Action i Func przyjmują od 0 do 16 parametrów
       * Action action = () => Console.WriteLine("Hello"); //action bez parametrów
       * Func<int> getNumber = () => 42; //func bez parametrów - tylko zdefiniowanie typu zwracanego
       * Func<T1, ..., T16, TReturn> //func - maksymalnie 16 parametrów + typ zwracany
       * pod spodem istnieją przeciążenia Action|Func dla każdej liczby parametrów
     * Func - ostatni parametr wskazuje typ który ma być zwracany
     * Action - nic nie zwraca - działa jak metoda void
     */
    
    public void ProcessOrder(Order order, Action<Order> afterCreatedCallback)
    {
        Console.WriteLine($"Processing order {order.OrderNumber}...");

        //wywołanie delegatu
        //czyli wywoływana metoda ProcessOrder dostarczyła jako argument lamdę
        //ta lamba jest wywoływana poniżej z przekazaniem jakiegoś argumentu
        //argument trafia do lamby w miejscu wywołania metody
        //logika w body lamby obsługuje ten argument
        afterCreatedCallback(order);
    }

    //tutaj 1 parametr typu Order oraz zwracana wartość typu bool
    public bool ValidateOrder(Order order, Func<Order, bool> validator)
    {
        //nie wiemy, jaka dokładnie będzie logika walidacji
        //implementujemy tą logikę na zewnątrz metody
        return validator(order);
    }

    //implementacja metody z IPrintable
    public void Print()
    {
        Console.WriteLine("[OrderService]");
    }
}