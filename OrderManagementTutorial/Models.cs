namespace OrderManagementTutorial;

/* w C# zwykle trzyma się zasadę: 1 plik = 1 główna klasa publiczna
 * technicznie w jednym pliku może być wiele klas
 * ale w większych projektach lepiej rozdzielać klasy do osobnych plików
 * dostęp do klas zależy od namespace a nie od struktury plików
 * klasa może być:
 * public - widoczna poza projektem
 * internal - widoczna tylko w tym projekcie - domyślna wartość dla klas
 * private - tylko dla klas zagnieżdżonych
 * protected - tylko dla klas zagnieżdżonych
 * top-level class (również static|abstract):
 * może być public | internal
 * nie może być private | protected
 * klasa zagnieżdżona (również static|abstract):
 * może mieć wszystkie modyfikatory - jak pola i metody
 * może być private | public | internal | protected
 */

/* abstract - klasa nie może być instancjonowana
 * BaseEntity e = new BaseEnetity(); //exception
 * służy do oznaczania klas nadrzędnych dziedziczonych
 * jeśli klasa zawiera co najmniej jedną metodę abstrakcyjną - sama również musi być abstrakcyjna
 * wtedy wymusza na klasie dziedziczącej implementację takiej metody
 * klasa abtrakcyjna może mieć normalne pola i metody nieabstrakcyjne
 * brak anonimowych klas w C#
   * nie da się tworzyć instancji klas abstrakcyjnych z dostarczeniem implementacji metod abstrakcyjnych ad-hoc (jak w JAVA)
 * abstract a sealed
   * klasa nie może być jednocześnie abstract i sealed
   * abstract blokuje tworzenie instancji ale zezwala na dziedziczenie (wymaga)
   * sealed blokuje dziedziczenie ale pozwala na tworzenie instancji
   * jeśli klasa abstrakcyjna ma sens tylko gdy jest dziedziczona - to łączenie z sealed który blokuje dziedziczenie jest bez sensu
   * klasa static jest specyficzna bo łączy cechy abstract + sealed - blokowanie dziedziczenia + blokowanie tworzenia instancji
 * */
public abstract class BaseEntity
{
    /* protected:
     * dostępne w tej klasie
     * dostępne w klasach pochodnych
     * niedostępne z zewnątrz
     * {get; }
     * pole jest tylko do odczytu - read-only
     * analogia final w Java
     * po utworzeniu instancji nie można zmienić wartości - nawet wewnątrz klasy (np. metodami klasy)
     * wartość można ustawić tylko w konstruktorze lub przy samym polu
     * */
    protected DateTime CreatedAt { get; }

    //public - pole dostępne z zewnątrz klasy
    // {get; set; } - opakowuje pole w property
    //dobra praktyka - aby nie udostępniać public fields bezpośrednio - tylko używać {get; set; }
    public int Id { get; }

    /* dostęp do konstruktora:
       * public
         * klasa - można tworzyć instancje (standard)
         * klasa abstrakcyjna - trochę bez sensu, ale legalne
         * klasa statyczna - modyfikatory nielegalne
       * protected
         * klasa - blokada przed tworzeniem instancji
         * klasa abstrakcyjna
            - dostęp do konstruktora tylko przez dziedziczenie
            - przekazywanie argumentów wyżej z konstruktora klasy dziedziczącej
            - standard dla klas abstrakcyjnych
         * klasa statyczna - modyfikatory nielegalne
       * private
         * klasa
            - blokada przed tworzeniem instancji
            - dostęp do konstruktora wewnątrz klasy
            - typowe przy singletonach - klasa ma publiczne pole statyczne z 1 instancją samej siebie
         * klasa abstrakcyjna - blokuje dziedziczenie - trochę bez sensu, ale legalne
         * klasa statyczna - modyfikatory nielegalne
     */
    protected BaseEntity(int id)
    {
        Id = id;
        CreatedAt = DateTime.Now; //pole read-only inicjalizowane w konstruktorze
    }

    //virtual oznacza że metoda może zostać nadpisana w klasie pochodnej
    //metodę można nadpisać tylko gdy jest oznaczona jako virtual|abstract
    //metodę virtual można nadpisać
    //metodę abstract trzeba nadpisać
    //metody bez virtual nie da się nadpisać
    //metoda nadpisująca wymaga jawnego oznaczenia override
    public virtual string GetBasicInfo()
    {
        return $"Id: {Id}, CreatedAt: {CreatedAt.ToString("yyyy-MM-dd HH:mm")}";
    }
    
    //metoda abstrakcyjna
    //metoda bez implemenetacji body
    //każda klasa dziedzicząca musi zdefiniować zaimplementować tą metodę
    //gdy klasa posiada choć jedną metodę abstrakcyjną - ta klasa musi być również zdefiniowana jako abstrakcyjna
    //inaczej błąd - abstract method in non-abstract class
    //metody w klasie muszą być explicit oznaczone jako abstract
    //nie wystarczy utworzyć nagłówek metody bez body - tak jak w interfejsie
    //metody klas domyślnie dostarczają implementacji - a wyjątkowo są abstrakcyjne
    //metody interfejsów domyślnie są abstrakcyjne - a wyjątkowo dostarczają implementacji
    public abstract string GetEntityInfo();
    
}

//klasa Product dziedziczy po klasie BaseEntity
//oznaczane za pomocą :
//C# nie implementuje wielodziedziczenia - można dziedziczyć tylko po 1 klasie
//dozwolone: klasa bazowa + wiele interfejsów
//składnia: public class Product: BaseEntity, IPrintable, IComparable<Product>
//kolejność ma znaczenie - najpierw klasa, potem lista interfejsów
public class Product : BaseEntity
{
    /* modyfikatory pól i properties
     * private - dostęp tylko wewnątrz klasy
     * protected - dostęp wewnątrz klasy + w klasach dziedziczących
     * internal - dostęp w całym projekcie
     * public - dostęp wszędzie
     * brak modyfikatora - domyślnie ustawiane jako private
     */

    /* accessors
     * domyślnie dziedziczy modyfikator po property - gdy nie zdefiniowano modyfikatora przy get; lub set;
     * int X { get; set; } >> private int X { private get; private set; }
     * public int X { get; set } >> public int X { public get; public set; }
     * acessor get; oraz set; może mieć swoje własne ustawienie modyfikatora
     * public int X { get; private set; }
     * accessor NIE MOŻĘ być bardziej widoczny niż property - błąd kompilacji
     * private int X { public get; protected set; }
     *accessor może być bardziej restrykcyjny
     * public int X { get; private set; }
     * public int X { get; protected set; }
     * public int X { protected get; protected set; }
     * legalne ale bez sensu - mimo deklaracji public zachowuje się jak protected
     * protected int X { get; set; } - poprawnie
     * public int X { private get; private set; }
     * legalne ale bez sensu - mimo deklaracji public zachowuje się jak private
     * private int X { get; set; }
     * najczęstsze wzorce:
     * public int X { get; set; }
     * public int X { get; private set; }
     * public int X { private get; set; }
     *
     */

    /* auto-property
     * kompilator pole Name opakowuje w property i tworzy implicite pole prywatne _name

        private string _name;
        public string Name
        {
          get { return _name; }
          set { _name = value; }
        }
    */
    //dobra praktyka - każde pole public opakować do property (właściwość)
    //właściwość pozwala dodać logikę w przyszłości (np. walidacja)
    public string Name { get; set; }

    //pole prywatne - dostęp wewnątrz klasy - brak dostępu z zewnątrz lub w klasach pochodnych
    //z zewnątrz nie można zrobić product._netPrice
    //pole utworzone do obsługi property NetPrice (niżej)
    private decimal _netPrice;

    //property z własną logiką accessor'ów get; oraz set;
    //getter i setter korzysta z prywatnego pola _netPrice - dobra praktyka
    public decimal NetPrice
    {
        get => _netPrice; //prostszy zapis
        //get { return _netPrice; }
        set
        {
            if (value < 0) throw new ArgumentException("Cena netto nie może być ujemna.");
            _netPrice = value;
        }
    }


    //statyczna property
    //należy do klasy Product, a nie do konkretnego produktu
    //dostęp przez Product.CreatedProductsCount
    //reguły dotyczące modyfikatorów public|internal|protected|private są identyczne dla pól statycznych|niestatycznych
    // {get; private set; } - możliwość zmiany wartości tylko w klasie - odczytu poza klasą
    public static int CreatedProductsCount { get; private set; }


    public decimal VatRate { get; set; }


    //konstruktor główny
    //klasa Product dziedziczy po klasie BaseEntity
    //konstruktor BaseEntity to: protected BaseEntity(int id){...}
    //klasa nadrzędna wymaga przekazania int id
    // : base() służy do przekazywania argumentów do klasy nadrzędnej
    // : base(id) działa jak super(id) w Java - przekazujemy argument id do klasy nadrzędnmej BaseEntity
    public Product(int id, string name, decimal netPrice, decimal vatRate) : base(id)
    {
        this.Name = name;
        this.NetPrice = netPrice;
        //this opcjonalne - brak konfliktu nazw - kompilator wie, że chodzi o pole obiektu
        VatRate = vatRate;

        //Product opcjonalne - brak konfliktu nazw - kompilator wie, że chodzi o pole statyczne
        //{ get; private set;} - możliwość modyfikacji pola statycznego wewnątrz klasy
        Product.CreatedProductsCount++;
    }

    //przeciążony konstruktor - mniej parametrów
    //ustawia domyślny VAT 23%
    // : this() służy do wywołania innego konstruktora tej samej klasy
    //używamy albo :this() albo :base()
    // :this() w konstruktorze przeciążonym który wywołuje konstruktor główny
    // :base() w konstruktorze głównym który przekazuje argumenty do konstruktora klasy nadrzędnej
    public Product(int id, string name, decimal netPrice) :
        this(id, name, netPrice, 0.23m) //wywołanie konstruktora głównego
    {
        //this(id, name, netPrice, 0.23m) - nielegalne w ciele konstruktora!
        //wywołanie this() tylko w nagłówku
    }

    //ewentualnie jako property read-only { get; }
    //public decinal GrossPrice {get {return NetPrice * (1 + VatRate);} }
    //public decinal GrossPrice {get => NetPrice * (1 + VatRate);} - krótszy zapis
    //public decimal GrossPrice => NetPrice * (1 + VatRate);  - najkrótszy zapis
    public decimal GetGrossPrice()
    {
        return NetPrice * (1 + VatRate);
    }

    //przeciążanie metod
    //sygnatura metody: nazwa + typy parametrów + liczba parametrów + kolejność parametrów
    //przeciążenie - ta sama nazwa + ten sam typ zwracany - różna liczba parametrów / różne typy parametrów / różna kolejność parametrów
    //niedozwolone wiele metod o tej samej nazwie i parametrach - ale z różnym typem zwracanym
    public string GetDescription()
    {
        return $"{Name}, netto: {NetPrice}, brutto: {GetGrossPrice()}";
    }

    public string GetDescription(string prefix)
    {
        return
            $"{prefix}: {this.GetDescription()}"; //this opcjonalnie - kompilator sam znajdzie odpowiednią metodę do wywołania
    }

    //override - nadpisanie metody z klasy nadrzędnej
    //metoda GetBasicInfo w klasie nadrzędnej jest opisana jako virtual
    public override string GetBasicInfo()
    {
        //base.GetBasicInfo(); //odwołanie się do metody z klasy nadrzędnej
        return $"Product Id: {Id}, Name: {Name}"; //base.Id, this.Name
    }

    // virtual - umożliwienie klasom pochodnym nadpisania metody
    // klasa pochodna DigitalProduct nadpisuje tą metodę
    public virtual string GetShortTypeName()
    {
        return "Product";
    }
    
    //implementacja metody abstrakcyjnej z klasy nadrzędnej BaseEntity
    //klasy podrzędne - DigitalProduct - nie muszą już dostarczać implementacji
    //wystarczy że metoda abstrakcyjna jest zaimplementowana RAZ w łańcuchu dziedziczenia
    //przez klasę bezpośrednio dziedziczącą po klasie abstracyjnej
    //ale metoda w Product jest override - więc DigitalProduct może ją nadpisać
    public override string GetEntityInfo()
    {
        return $"Product: {Id}, {Name}";
    }
    
    
    
}

//dziedziczenie DigitalProduct >> Product >> BaseEntity
public class DigitalProduct : Product
{
    //dodatkowe pole którego brak w Product
    //klasa DigitalProduct w ten sposób rozszerza klasę Product o charakterystyczne cechy
    public string DownloadUrl { get; set; }

    public DigitalProduct(
        int id,
        string name,
        decimal netPrice,
        decimal vatRate,
        string downloadUrl
    ) : base(id, name, netPrice, vatRate) //przekazywane do Product; z kolei Product przekaże id do BaseEntity
    {
        DownloadUrl = downloadUrl;
    }

    //nadpisujemy metodę z klasy Product
    public override string GetShortTypeName()
    {
        return "Digital product";
    }

    /* para metod virtual-override w klasie nadrzędnej-podrzędnej wprowadza POLIMORFIZM
     * utworzenie instancji klasy podrzędnej jako typu klasy nadrzędnej powoduje
     * że wywołanie metody virtual-override wywoła metodę klasy PODRZĘDNEJ
     * aby temu przeciwdziałać - metoda klasy podrzędnej zamiast słowa override używa słowa new
     * słowo new wyłącza polimorfizm
     * wtedy utworzenie instancji klasy podrzędnej jako typu klasy nadrzędnej powoduje
     * że wywołanie metody virtual-new wywoła metodę klasy NADRZĘDNEJ
     * gdy tworzę instancję klasy podrzędnej jako typu klasy podrzędnej - zawsze wywoła się metoda klasy podrzędnej
     * słow new steruje włączaniem/wyłączaniem polimorfizmu i decydowaniem - która klasa powinna się wywołać
     */
    //gdy klasa nadrzędna posiada metodę GetDescription - bez override!
    //w klasie podrzędnej możemy ją zdefiniować ze słowem kluczowym new - tworzymy niezależną od polimofrizmu metodę
    //słowo kluczowe new - wprowadza method hiding - ukrywanie metody
    public new string GetDescription()
    {
        return $"{Name}, brutto: {GetGrossPrice()}, download: {DownloadUrl}";
    }
}

public class Order : BaseEntity
{
    //read-only
    public int OrderNumber { get; }

    public string CustomerName { get; set; }

    //lista produktów w zamówieniu
    //getter publiczny, setter prywatny
    //z zewnątrz można odczytać Products, ale nie można podmienić całej listy
    public List<Product> Products { get; private set; }

    public Order(int orderNumber, string customerName) : base(orderNumber)
    {
        OrderNumber = orderNumber;
        CustomerName = customerName;
        Products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public decimal GetTotalGrossValue()
    {
        decimal sum = 0;
        foreach (Product product in Products) sum += product.GetGrossPrice();
        return sum;
    }

    public string GetSummary()
    {
        return $"Order {OrderNumber}, customer: {CustomerName}, total gross: {GetTotalGrossValue()}";
    }
    
    //implementacja metody abstrakcyjnej z klasy nadrzędnej BaseEntity
    public override string GetEntityInfo()
    {
        return $"Order: {Id}, {CustomerName}";
    }
}


public class OrderStatusHistory
{
    //private List<Entry> Entries { get; } = new List<Entry>();  //alternatywnie property
    //semantycznie:
      //pole - dane wewnętrzne
      //property - właściwość obiektu
    //dla wewnętrznych kolekcji częściej używa się prywatnego pola
    private readonly List<Entry> _entries = new List<Entry>();  //Entry to klasa wewnętrzna
    
    public void AddEntry(string status)
    {
        _entries.Add(new Entry(status, DateTime.Now));
    }

    public void PrintHistory()
    {
        foreach (Entry entry in _entries)
            Console.WriteLine($"{entry.Date:yyyy-MM-dd HH:mm:ss} -> {entry.Status}");
    }

    //klasa wewnętrzna
    // Jest logicznie związana z OrderStatusHistory.
    // Private oznacza, że nie da się jej użyć z zewnątrz.
    
    /* modyfikatory klasy wewnętrznej
       * public
         * klasa dostępna na zewnątrz 
         * var e = new OrderStatusHistory.Entry();
       * protected
         * klasa dostępna w klasach podrzędnych klasy OrderStatusHistory 
         * var e = new OrderStatusHistory.Entry();
         * var e = new Entry();  //prostszy zapis
       * private
         * klasa dostępna tylko w klasie zawierającej OrderStatusHistory
    */
    
    /* modyfikatory pól, własności i metod klasy wewnętrznej
       * analogicznie do klasy zwykłej
       * jeśli jest dostęp do klasy wewnętrznej i utworzono jej instancję
       * to dostęp do pól/metod jest identyczny jak w instancji klasy zwykłej
     */
    private class Entry
    {
        //dostęp do pola poprzez instancję Entry - read-only
        public string Status { get; }
        public DateTime Date { get; }

        public Entry(string status, DateTime date)
        {
            Status = status;
            Date = date;
        }
    }
}