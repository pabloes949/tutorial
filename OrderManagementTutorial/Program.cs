using OrderManagementTutorial;

//w programie może być więcej niż 1 klasa - C# na to pozwala (inaczej jak w java)
//nie obowiązuje zasada 1 klasa na 1 plik - choć jest to dobrą praktyką
//nazwa pliku nie musi odzwierciedlać nazwy klasy

// klasa bez konstruktora - skrócony sposób definiowania pól
// tzw. składnia object initializer
//  Student student1 = new Student
//  {
//      Name = "Julia",
//      Age = 20,
//      Grades = new List<double>(){4.5, 3.5, 4, 5, 5}
//  };
//
//  //standardowe utworzenie instancji i deklaracja pól
  // Student student2 = new Student();
  // student2.Name = "Julia";
  // student2.Age = 20;

{
    //metody z parametrem out - przekazywanie wartości do parametru
}

{
    //metoda z parametrem ref - przekazywanie referencji
}

{
    //generyki
    //można używać bezpośrednio value types
}

{
    //######################################
    Console.WriteLine("-------- Tworzenie instancji --------");
    //######################################

    //Product dziedziczy po BaseEntity, więc ma Id
    Product laptop = new Product(1, "Laptop Dell", 5000m, 0.23m);

    //named arguments
    //można przekazywać argumenty z podaniem nazwy parametru
    //to pozwala przekazać argumenty w innej kolejności
    //zastosowanie do konstruktorów/metod
    Product laptop_2 = new Product(
        id: 1,
        name: "Laptop Dell",
        netPrice: 5000m,
        vatRate: 0.23m //m to suffix dla decimal
    );
    
    //wywołanie getterów
    Console.WriteLine(laptop.Name); //"Laptop Dell"
    Console.WriteLine(laptop.NetPrice); //5000m

    //wywołanie metody
    Console.WriteLine(laptop.GetGrossPrice()); //zwraca decimal

    //setter — zmieniamy cenę netto
    //w setterze jest walidacja, więc cena nie może być ujemna
    //laptop.NetPrice = -5200m; //ArgumentException
    laptop.NetPrice = 5200m;
    Console.WriteLine(laptop.GetDescription()); //Laptop Dell, netto: 5200, brutto: 6396,00
    Console.WriteLine();
}

{
    //######################################
    Console.WriteLine("-------- Przeciążanie konstruktorów --------");
    //######################################
    
    //konstruktor uproszczony — bez podania VAT
    //w klasie Product ustawimy domyślny VAT
    Product mouse = new Product(2, "Mysz Logitech", 150m);  //bez [3] argumentu
    Console.WriteLine(mouse.GetDescription());
}

{
    //######################################
    Console.WriteLine("-------- Dziedziczenie i polimorfizm --------");
    //######################################
    
    //DigitalProduct dziedziczy po Product
    //ma wszystko, co Product + dodatkowe pole DownloadUrl
    DigitalProduct license = new DigitalProduct(
        id: 3,
        name: "Licencja Office",
        netPrice: 1000m,
        vatRate: 0.23m,
        downloadUrl: "https://example.com/download"
    );

    Console.WriteLine(license.GetDescription());
    
    //polimorfizm
    //zmienna typu Product może przechowywać obiekt klasy pochodnej DigitalProduct
    //obiekt traktownay jak Product, ale zachowuje się jak DigitalProduct
    Product productAsBase = license; //faktyczny obiekt - DigitalProduct
    Console.WriteLine(productAsBase.GetDescription());
    // jeżeli metoda GetDescription jest virtual w Product + override w DigitalProduct
    // zostanie wywołana wersja z DigitalProduct
}

{
    //######################################
    Console.WriteLine("-------- Interfejs --------");
    //######################################

    //OrderService implementuje interfejs IOrderService
    //dzięki temu możemy używać typu interfejsu zamiast konkretnej klasy
    IOrderService orderServiceA = new OrderService(); //typ interfejsu
    
    Order order = new Order(1001, "Paweł");

    order.AddProduct(new Product(1,"laptop",1700));
    order.AddProduct(new Product(2,"mouse",100));
    order.AddProduct(new Product(3,"license",300));
    Console.WriteLine(order.GetSummary());
    
    //LogOrder to metoda domyślna w interfejsie IOrderService - czyli to interfejs dostarcza body
    //jeśli klasa ma własną implementację LogOrder() - to działa POLIMORFIZM
    //gdy instancja jest typu klasy: to wywoła się metoda klasowa (normalne zachowanie)
    //gdy instancja jest typu interfejsu: to również wywoła się metoda klasowa (działa polimorfizm jak przy dziedziczeniu klas)
    orderServiceA.LogOrder(order); //brak implementacji tej metody w klasie więc wywołuje się metoda z interfejsu
    
    //aby klasa mogła użyć domyślnej metody interfejsu - musi być typu interfejsu
    //gdy tworzymy instancję która jest typu klasy - brak dostępu do domyślnych metod interfejsu
    //chyba że klasa implementująca interfejs nadpisze metodę z interfejsu - ale wtedy wywołujemy metodę z klasy a nie interfejsu
    //metoda nadpisująca w klasie nie ma dostępu do metody interfejsu za pomocą base.LogOrder()
    //należy rzutować: ((IOrderService)this).LogOrder(order);
    OrderService orderServiceB = new OrderService(); //typ klasy
    //orderServiceB.LogOrder(order); //nie zadziała - bo brak implementacji tej metody w klasie
    
}

{
    //######################################
    Console.WriteLine("-------- Action<T>, Func<T, R> --------");
    //######################################
    /* Action<T> to funkcja która
     *   przyjmuje parametr typu T
     *   nic nie zwraca (void)
     *
     * Func<T, R> to funkcja która
     *   przyjmuje parametr typu T
     *   zwraca wartość typu R
     * 
     */
    
    Action<Order> afterOrderCreated = (createdOrder) =>
    {
        Console.WriteLine($"Utworzono zamówienie nr {createdOrder.OrderNumber}");
    };
    
    IOrderService orderService = new OrderService();
    Order order = new Order(1001, "Paweł");
    order.AddProduct(new Product(1,"laptop",1700));
    order.AddProduct(new Product(2,"mouse",100));
    
    //przekazujemy funkcję callback do metody
    //metoda w środku wywołuje funkcję callback w odpowiednim momencie procesowania instrukcji
    orderService.ProcessOrder(order, afterOrderCreated);
    
    //funkcję callback można przekazać jako argument bezpośrednio
    orderService.ProcessOrder(order, (o)=>
    {
        Console.WriteLine($"Utworzono zamówienie nr {o.OrderNumber}");
    });


    //gdy 1 instrukcja - konstrukcja { return ... } niewymagane
    Func<Order, bool> orderValidator = (o) => o.Products.Count > 0 && o.GetTotalGrossValue() > 0;

    //metoda ValidateOrder wywołuje funkcję orderValidator i oczekuje wartości bool
    //następnie tą wartość bool procesuje i zwraca isValid
    bool isValid = orderService.ValidateOrder(order, orderValidator);
    Console.WriteLine($"Czy zamówienie jest poprawne? {isValid}");
    
}

{
    //######################################
    Console.WriteLine("-------- Klasa statyczna --------");
    //######################################
    
    //MoneyFormatter to klasa statyczna
    //nie tworzymy instancji tej klasy
    //używamy jej metod bezpośrednio przez nazwę klasy

    Product laptop = new Product(1, "laptop", 1700);
    string laptopPrice = MoneyFormatter.FormatPln(laptop.GetGrossPrice());
    Console.WriteLine(laptopPrice);
    
}

{
    //######################################
    Console.WriteLine("-------- Pola statyczne --------");
    //######################################
    
    //pole statyczne należy do klasy, a nie do konkretnego obiektu
    //zliczamy, ile produktów utworzono
    Console.WriteLine($"Liczba utworzonych produktów: {Product.CreatedProductsCount}");

    
}


{
    //######################################
    Console.WriteLine("-------- Typy generyczne --------");
    //######################################
    
    //klasa GenericRepository<T> może przechowywać dowolny typ
    //tworzymy repozytorium produktów
    //typ określamy przy tworzeniu instancji
    GenericRepository<Product> productRepository = new GenericRepository<Product>();
    //var productRepository = new GenericRepository<Product>(); //prostszy zapis
    
    productRepository.Add(new Product(1,"laptop",1700));
    productRepository.Add(new Product(2,"mouse",100));
    productRepository.Add(new Product(3,"license",300));
    productRepository.PrintAll(p => p.GetDescription());

    //metoda generyczna z własnym typem U
    //wówczas nie odwołuje się do typu instancji
    //należy go zdefiniować przy wywołaniu metody
    //zdefiniowanie typu <> może być redundant - jeśli kompilator jest w stanie sam rozpoznać typ
    //np. po typie parametru
    productRepository.PrintOtherValue<string>("test");
    
    //klasa statyczna generyczna
    //metoda Max() odwołuje się do typu zdefiniowanego dla klasy
    int maxInt = GenericHelper<int>.Max(10, 20);
    decimal maxDecimal = GenericHelper<decimal>.Max(99.99m, 49.99m);

    //typ klasy T = int
    //ale metoda ma własny typ U = decimal
    //typ klasy T nie ma tu znaczenia
    //<decimal> przy Min<decimal>() is redundant
    //kompilator sam wnioskuje typ generyczny po typie przekazywanych parametrów 
    decimal min = GenericHelper<int>.Min<decimal>(10.5m, 7.2m);
    //int min = GenericHelper<int>.Min<decimal>(10.5m, 7.2m); //wszystkie typy (zwracany + parametrów) muszą być spójne, tak jak U w nagłówku metody
    //decimal min = GenericHelper<int>.Min<int>(10.5m, 7.2m); //to też nie zadziała
    
    
    Console.WriteLine($"Max int: {maxInt}");
    Console.WriteLine($"Max decimal: {maxDecimal}");

}

{
    //######################################
    Console.WriteLine("-------- Klasa wewnętrzna --------");
    //######################################
    
    // OrderStatusHistory.Entry to klasa zdefiniowana wewnątrz innej klasy
    OrderStatusHistory history = new OrderStatusHistory();
    history.AddEntry("Created");
    history.AddEntry("Paid");
    history.AddEntry("Shipped");
    history.PrintHistory();
    
    //dostęp do klasy wewnętrznej - pod warunkiem że jest public
    //OrderStatusHistory.Entry e = new OrderStatusHistory.Entry("status", DateTime.Now);

}


