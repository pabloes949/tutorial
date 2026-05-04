namespace OrderManagementTutorial;

/* Interfejs
   * opisuje kontrakt - klasa która go implementuje musi mieć dany zestaw metod/właściwości
   * konwencja nazewnictwa: IPrintable, IComparable 
   * może zawierać:
     * metody (nagłówki)
     * properties
     * metody domyślne (nagłówki + body) 
     * elementy statyczne
   * nie przechowuje stanu obiektu
     * brak pól jak w instancjach klas
 */

/* modyfikatory
   * top-level interfejs działa jak top-level klasa
     * dopuszczalne modyfikatory: public | internal
   * zagnieżdżony interfejs działa jak zagnieżdżona klasa
     * dopuszczalne modyfikatory: public | internal | protected | private
 */

//interfejs generyczny
//operuje na dowolnym typie T
//klasa/interfejs dziedziczący będzie musiał zdefiniować ten typ
//wówczas pod T zostanie podstawiony dany typ

//typ generyczny jest elastyczny:
//public interface IProductService : IBase<Product>
//public interface IOrderService : IBase<Order>
public interface IBase<T>
{
    T GetById(int id); //oznaczenie typu zwracanego
    void Add(T item); //oznaczenie typu parametru
    IEnumerable<T> GetAll(); //oznaczenie typu elementu kolekcji
    
    //metoda implementująca dany interfejst może przesłonić metody z implementowanego interfejsu
    //ale to trochę niecelowe i mylące - bo interfejsy służą rozszerzaniu kontraktu
    //jeśli interfejs przesłania metodę interfejsu nadrzędnego - metoda musi użyć słowa kluczowego new
}

//interfejs nie może dziedziczyć po klasie
//ale może implementować inne interfejsy
//wtedy klasa implementująca musi zaimplementować metody obu interfejsów
//implementancja interfejsu przez interfejst po prostu rozszerza kontrakt
//interfejs implementujący inny interfejs nie musi definiować jego metod (dodawać body) - on je "dziedziczy"
//IOrderService implementuje IBase a jednocześnie definiuje typ T jako Order
//public interface IOrderService<T>: IBase<T> - przekazałby zdefiniowanie typu dalej - do klasy implementującej
public interface IOrderService: IBase<Order>
{
    //public jest domyślny - więc można pominąć
    //metoda bez implementacji
    //metody w interfejsie nie muszą być explicit oznaczone jako abstract - tak jak w klasach
    //wystarczy utworzyć nagłówek metody bez body
    //każda metoda interfejsu bez zdefiniowanego ciała jest abstract - więc można pominąć słowo abstract
    //metody interfejsów domyślnie są abstrakcyjne - a wyjątkowo dostarczają implementacji
    //metody klas domyślnie dostarczają implementacji - a wyjątkowo są abstrakcyjne
    //virtual jest nielegalne dla metod bez body
    abstract void PlaceOrder(Order order);
    
    
    void ProcessOrder(Order order, Action<Order> afterCreatedCallback);

    bool ValidateOrder(Order order, Func<Order, bool> validator);

    /* property w interfejsie
       * jest to wymaganie - aby klasa implementująca interfejs definiowała taką właściwość
       * właściwość w klasie musi być co najmniej tak dostępna jak wymaga interfejs
       * ale może mieć szerszy zakres dostępności
         * string serviceName { get; private set; } //ok bo rozszerzamy
         * string serviceName { private get; set; } //BŁĄD - get ma węższy zakres niż wymaga interfejs
    */
    public string ServiceName { get; }
    
    
    //metoda z domyślną implementacją
    //jeśli interfejs dostarcza body - klasa implementujaca nie musi tej metody implementować
    //w interfejsie metoda domyślna jest implicit virtual
    //w klasie należy explicit wskazać, że metoda jest virtual, aby można było ją nadpisać
    //w interfejsie z założenia (z natury interfejsu) metody domyśle służą nadpisywaniu
    //abstract jest nielegalne dla metod z body
    public virtual void LogOrder(Order order)
    {
        string msg = FormatLogMessage(order); // wywołanie prywatnej metody
        Console.WriteLine(msg);
    }

    //prywatna metoda
    //służ tylko jako metoda pomocnicza dla innych metod z domyślną implementacją
    //dostęp do prywatnych metod jest tylko wewnątrz interfejsu
    //prywatna metoda w interfejsie musi mieć body
    private string FormatLogMessage(Order order)
    {
        return $"[{DateTime.Now:HH:mm:ss}] Order #{order.Id} processed";
    }
    
}

//klasa może implementować wiele interfejsów
//odpowiednik "wielodziedziczenia kontraktów"
public interface IPrintable
{
    void Print();
}