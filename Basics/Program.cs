/* STRUKTURA PLIKÓW
 *   Solution
 *     .sln
 *     kontener na projekty / repozytorium - może zawierać 1 lub wiele projektów
 *   Project
 *     .csproj
 *     konkretna aplikacja / biblioteka - w ramach solucji
 *     Program.cs - punkt wejścia - posiada każdy projekt
 *       Program.cs - konwencja
 *       ale plik moze się nazywać inaczej
 *   Project types
 *     Console App
 *       ma punkt wejścia Main() - można uruchamiać
 *         Main() to metoda w klasie o dowolnej nazwie
 *         kompilator szuka metody static Main(String [])
 *         w przypadku duplikatów - bład: Program has more than one entry point
 *       top-level statements
 *         od .NET 6
 *         konstrukcja klasy z static Main() niewymagana
 *         kompilator sam generuje Main() i opakowuje kod z pliku Program.cs (lub innego uruchomieniowego)
 *     Class library
 *       zawiera klasy, metody, logikę
 *       brak punktu wejścia Main - nie można uruchamiać
 *       używana przez inne projekty
 *       1 solucja może zawierać np. 1 console app + 2 class libraries
 */

using Basics;
using System.Globalization;

{
    Console.WriteLine("\n\n#### Wyświetlanie i pobieranie danych od użytkownika ####\n\n");

    Console.WriteLine("Hello World"); //wypisuje tekst i przechodzi do nowej linii
    Console.Write("hello "); //wypisuje tekst ale nie przechodzi do nowej linii

    Console.WriteLine("Give name: ");
    string name = Console.ReadLine(); //pobieranie danych od użytkownika - zawsze zwraca string
    Console.WriteLine("");

    Console.WriteLine("Give age: ");
    int age = int.Parse(Console.ReadLine()); //program wyrzuci wyjątek gdy nie sparsuje string na int

    //TryParse
    //zwraca bool: false gdy parsowanie się nie uda - zamiast rzucać wyjątek
    //tworzy zmienną i zwraca do niej wynik - wartość domyślna gdy parsowanie się nie uda; int: 0
    //out - konstrukcja która zwraca wartość poprzez parametr - do istniejącej zmiennej lub tworzy własną
    Console.WriteLine("Give salary: ");
    if (int.TryParse(Console.ReadLine(), out int salaryInt)) //TryParse zwraca boolean
        Console.WriteLine($"{name} earnings: {salaryInt}$"); //string interpolation
}

{
    Console.WriteLine("\n\n#### String interpolation ####\n\n");
    int age = 35;
    double weight = 80.5;

    //bez potrzeby parsowania do string
    //kompilator automatycznie wywoła age.toString()
    Console.WriteLine($"Wiek: {age}, waga: {weight}");
    Console.WriteLine("Wiek: " + age + ", waga: " + weight); //alternatywnie
    Console.WriteLine($"{null}"); // "" - null traktowane jako pusty tekst
}

{
    Console.WriteLine("\n\n#### Value types ####\n\n");

    /* value types przechowują swoją wartość bezpośrednio - bez referencji
     * value types: int, double, bool, char, DateTime, struct
     * w C# wszystko jest typem (struct albo class)
     * wszystkie value types w C# są strukturami - struct
     *   System.Int32  > alias: int
     *   System.Double  > alias: double
     *   System.Boolean  > alias: bool
     * na value types można wywoływać metody bezpośrednio - bo są obiektem typu struct - który ma metody i własności
     * value types nie mogą być null
     */

    //niezależność kopii
    int a = 5;
    int b = a;
    b = 10;
    Console.WriteLine($"a: {a}, b: {b}"); //a: 5; b: 10

    //typy bez aliasu
    System.Int32 age = 22; //pełny typ int bez aliasu
    age++;
    Console.WriteLine($"age: {age}"); //23

    //wywoływanie metod
    int x = 10;
    string s = x.ToString();
}

{
    Console.WriteLine("\n\n#### var ####\n\n");
    /* var to słowo kluczowe do automatycznej dedukcji typu
     * var nie oznacza - dowolnego typu (jak w JS)
     * typ jest ustalany w czasie kompilacji - jest dedukowany po wartości
     * użycie var wymaga inicjalizacji zmiennej wartością (wymagane do dedukcji typu)
     * używamy gdy
     *   typ jest oczywisty
     *   aby skrócić zapis
     *   do typów anonimowych
     */

    var x = 10; //kompilator wie że to int
    var y = 10.5; //kompilator wie że to double

    // x = "test"; //typ jest stały i niezmienny
    // var z;  //brak inicjalizacji wartością - nielegalne

    Dictionary<string, int> listA = new Dictionary<string, int>();
    var listB = new Dictionary<string, int>(); //alternatywnie - krótszy zapis
    Dictionary<string, int> listC = []; // target-typed new
    Dictionary<string, int> listD = new(); // target-typed new
    //var listE = new();  //nielegalne

    //var w pętlach
    foreach (KeyValuePair<string, int> item in listA) Console.WriteLine($"{item.Key}: {item.Value}");
    foreach (var item in listB) Console.WriteLine($"{item.Key}: {item.Value}"); //alternatywnie

    //var w typach anonimowych jest wymagany
    var person = new { name = "Amelia", age = 25 }; //nie ma innej możliwości deklaracji takiej zmiennej
}


{
    Console.WriteLine("\n\n#### nullable value types ####\n\n");

    /* nullable value types można zapisywać jako typ?
     * kompilator zamienia go w Nullable<typ> - czyli struct który opakowuje wartość, pozwala na null, ma dodatkowe metody
     * nullable nie jest potrzebny przy reference types - bo one mogą być null
     * nullable value dotyczy value types
     */

    //int age = null; //błąd kompilacji
    //pozwalamy aby zmienna typu int mogła przyjmować null
    int? age = null; //ok

    //string jest reference type - ale zachowuje się nieco inaczej
    //zasadniczo dopuszczalne bo string - reference type - null dopuszczalne z natury rzeczy
    //może dać warning przy kompilacji - gdy tak ustawione środowisko
    string name = null;

    //tu nie tworzy się Nullable<string> - bo nie ma takiej potrzeby
    //to tylko informacja dla kompilatora
    string? profession = null; //równoważne z: string profession = null;


    //metoda HasValue:bool
    int? a = null; //skrót od Nullable<int>
    if (a.HasValue) Console.WriteLine($"a: {a}");

    //metoda Value
    double? x = null;
    //Console.WriteLine($"x: {x}"); //gdy x == null - wywołanie metody Value wyrzuci wyjątek
    //System.InvalidOperationException: Nullable object must have a value.

    Nullable<int> b = null; //pełna składnia dla: int? b = null
    if (b.HasValue) Console.WriteLine($"b: {b.Value}");

    //operator ??
    int? c = null;
    int d = c ?? -1; //gdy c == null - ustaw wartość domyślną -1
    //czyli zabezpieczamy się - zawsze jest zwracana wartość nienullowalna
    Console.WriteLine($"d: {d}"); //-1
    var dd = c == null ? -1 : c; //alternatywny zapis z operatorem ternarnym

    int? e = 15;
    int f = e ?? -1;
    Console.WriteLine($"f: {f}"); //15

    //operator ??=
    int? ee = null;
    ee ??= 10; //zamień null na wskazaną wartość
    ee = ee == null ? 10 : ee; //alternatywny zapis z operatorem ternarnym
    Console.WriteLine($"ee: {ee}");

    //operator ? przy wywoływaniu metod
    //w Java wywołanie metody na obiekcie null wyrzuci wyjątek
    //w C# można się przed tym zabezpieczyć za pomocą operatora ? przed wywołaniem metody
    int? g = null;
    Console.WriteLine($"g: {g?.ToString()}"); //zwraca null i nic nie wywołuje - WriteLine wypisze NIC

    string? word = null;
    //gdy zmienna to null i nie da się wywołać metody - zwracany null
    //dlatego wymagany typ bool? zamiast bool - bo może zwrócić true|false|null
    bool? searchLetter = word?.Contains('a');
    Console.WriteLine($"Has searched letter: {searchLetter}");

    //metoda getValueOrDefault
    int? h = null;
    int i = h.GetValueOrDefault(); //0
    i = h.GetValueOrDefault(100); //100 - można podać własna wartość która zostanie zwrócona gdy h == null
    i = h ?? 100; //alternatywnie

    //operacje na null
    int? j = 5;
    int? k = null;
    int? l = j + k; //null - jeśli jakikolwiek operand to null
}

{
    Console.WriteLine("\n\n#### numeric types ####\n\n");

    /*
     * sbyte	-128 do 127	            8 bit
     * byte	    0 do 255	            8 bit
     * short	~ -32k do 32k	        16 bit
     * ushort	0 do 65k	            16 bit
     * int	    ~ -2 mld do 2 mld	    32 bit
     * uint	    0 do ~4 mld	            32 bit
     * long	    bardzo duże	            64 bit
     * ulong	bardzo duże dodatnie	64 bit
     *
     * float	mniejsza precyzja
     * double	większa precyzja
     * decimal	bardzo dokładny -finanse
     */

    int a = 10;
    double b = 3.14;
    decimal c = 19.99m; //suffix m

    //dzielenie liczb całkowitych
    int d = 5;
    int e = 2;

    Console.WriteLine(d / e); // 2 - ucina część ułamkową
    Console.WriteLine((double)d / e); // 2.5

    double f = 0.1 + 0.2; //0.30000000000000004
    decimal g = 0.1m + 0.2m; //0.3
}

{
    Console.WriteLine("\n\n#### castowanie typów ####\n\n");
    /* casting / rzutowanie
     * zmiana typu zmiennej na inny typ
     * działa dla róznych typów tej samej postaci (np. liczby):
     *   liczba-liczba
     *   obiekt-typ-obiekt
     * nie działa dla typów o innej strukturze danych:
     *   string-liczba-string
     *   kolekcja-kolekcja
     */

    //rzutowanie niejawne (automatyczne)
    //odbywa się wtedy gdy nie dochodzi do straty danych
    //int: 32bit >> double: 64bits;
    int a = 5;
    double b = a;

    //rzutowanie jawne (ręczne)
    //należy jawnie rzutować typy
    //wymagane gdy wiąże się z utratą danych
    //double: 64bits >> int: 32bit
    double c = 10.5346534;
    int d = (int)c; //10 - ucina część dziesiętną - bez zaokrąglania

    //wymagane przy dzieleniu liczb całkowitych
    int e = 15;
    int f = 4;
    int res = e / f; //utnie końcówkę
    double result = (double)e / f;

    //bezpieczne castowanie
    object o = "hello";
    string s = (string)o; //castowanie możliwe - brak wyjątków
    Console.WriteLine(s.Contains("l")); //true

    object oo = "hello";
    //int ii = (int)oo; //wyjątek: InvalidCastException: Unable to cast object of type 'System.String' to type 'System.Int32'

    string ss = o as string; //gdy castowanie niemożliwe - zwróci null
    Console.WriteLine($"ss is null: {ss is null}"); //false
    int? ii = o as int?; //gdy castowanie niemożliwe - zwróci null
    Console.WriteLine($"ii is null: {ii is null}"); //true

    object abc = "44"; //wymaga konwersji string >> int - rzutowanie nie wystarczy
    int? xx = (abc as int?) ?? 1; //spróbuj rzutować object na int, w przypadku niepowodzenia przypis 1 zamiast null
    Console.WriteLine($"xx: {xx}"); //1
}

{
    Console.WriteLine("\n\n#### reference types ####\n\n");
    /* przechowują adres (referencję) do danych (w pamięci) - zamiast samych danych
     * przypisanie obiektu nie tworzy jego kopii - tylko kolejną referencję do danych
     * typy referencyjne: class, string, array, object, interface
     * string - działa specyficznie bo jest niemutowalny (immutable)
     */

    //przypisywanie referencji
    //działa tak samo w przekazywaniu do parametru metody
    Person a = new Person();
    a.Name = "Karolina";

    Person b = a;
    b.Name = "Julia";

    Console.WriteLine(a.Name); //Julia
    Console.WriteLine(b.Name); //Julia - to ten sam obiekt

    //immutable string
    string c = "Hello";
    string d = c; //tworzy się kopia obiektu string

    d = "World";

    Console.WriteLine(c); //Hello
    Console.WriteLine(d); //World 

    //null
    Person? e = new Person();
    e = null; //usuwamy referencję do pamięci
    //Console.WriteLine(e.Name); //wyjątek: NullReferenceException
    Console.WriteLine(e?.Name); //jeśli e == null - nie wywoła metody/gettera
    
    //porównywanie reference types
    Person f = new Person();
    Person g = new Person();
    Console.WriteLine(f == g); //false - porównuje adresy
    Console.WriteLine(f.Equals(g)); //false
    
    //porównywanie obiektów string
    string h = "test";
    string i = "test";
    Console.WriteLine(h == i); //true; h.Equals(i)
}

{
    Console.WriteLine("\n\n#### tablice ####\n\n");
    /* obiekt reference type
     * ma stały rozmiar
     */

    int[] arrA = new int[5]; //wszystkie wartości default; int: 0
    arrA[0] = 10;
    arrA[1] = 20;
    arrA[2] = 30;

    int[] arrB = new int[5] { 10, 20, 30, 40, 50 }; //inicjalizacja wartościami
    //int[] arrB = [10, 20, 30, 40, 50]; //alternatywny zapis

    //tablice są reference type
    int[] arrC = arrB;
    arrB[4] += 5;
    Console.WriteLine(arrC[4]); //55

    //kopiowanie tablicy
    int[] arrD = (int[])arrA.Clone();

    Console.WriteLine(arrD[3]); //40
    Console.WriteLine(arrD.Length); // 5; Length jest własnością tablicy

    string[] arrE1 = ["Julia", "Amelia", "Malwina"]; //skrócona kontrukcja
    string[] arrE2 = {"Julia", "Amelia", "Malwina"}; //skrócona kontrukcja

    //iterowanie
    for (int iter = 0; iter < arrB.Length; iter++) Console.Write($"{arrB[iter]} | ");
    Console.WriteLine(); //nowa linia

    foreach (int item in arrA) Console.Write($"{item} | ");
    Console.WriteLine(); //nowa linia

    //tablica wielowymiarowa / 2D / macierzowa
    //wszystkie wiersze mają tą samą długość
    //w typie dodajemy przecinek
    int[,] matrixA = new int[2, 5]; //2 wiersze; 5 kolumn
    int[,] matrixB = new int[2, 4]
    {
        { 1, 2, 3, 4 },
        { 5, 6, 7, 8 }
    };
    Console.WriteLine(matrixB[1, 2]); //7

    //iteracja po elementach
    //wystarczy 1 foreach - tablica jest spłaszczana
    foreach (int item in matrixB) Console.Write($"{item} | ");
    Console.WriteLine($"Len: {matrixB.Length}"); //8


    //tablice jagged
    //tablica podtablic - każda podtablica może mieć różny rozmiar
    int[][] jaggedA = new int[2][]
    {
        new int[2] { 10, 20 },
        new int[5] { 30, 40, 50, 60, 70 }
    };
    Console.WriteLine(jaggedA[1][2]); //50

    //iteracja po elementach
    //wymagane pętle dla każdej warstwy
    foreach (int[] row in jaggedA) //iterowanie po tablicy podtablic
    foreach (int item in row) //iterowanie po podtablicy
        Console.Write($"{item} | ");

    Console.WriteLine();
}

{
    Console.WriteLine("\n\n#### porównywanie wartości i sprawdzanie typu ####\n\n");
    /* operator == | != - porównuje wartości lub referencje
     * operator is | is not - sprawdza typ
     * operator == | != - mogą być przeciążane (zmiana zachowania) podobnie jak w C++
     * operator is | is not - nie mogą być przeciążane
     * null jest specyficzny - można używać zamiennie == | != | is | is not
     *   null - to nie typ
     *   null - oznacza nic | brak wartości/referencji
     *   sprawdza czy podana wartość to null - daje ten sam efekt
     *   różnica w możliwości przeciążania operatorów == | !=
     */

    //value types - porównuje wartości
    int intA = 5;
    int intB = 5;
    Console.WriteLine($"intA == intB: {intA == intB}"); //true

    //reference types - porównuje referencje
    Animal dogAnimalA = new Animal("dog");
    Animal dogAnimalB = new Animal("dog");
    Console.WriteLine($"[Animal] == [Animal]: {dogAnimalA == dogAnimalB}"); //false

    //alternatywnie - specjalna metoda do porównywania referencji przekazanych obiektów
    Console.WriteLine(object.ReferenceEquals(dogAnimalA, dogAnimalB)); //false

    //string - jako reference type - wyjątek
    //porównuje wartość
    //string ma przeciążony operator ==
    string nameStringA = "Julia";
    string nameStringB = "Julia";
    Console.WriteLine($"string == string: {nameStringA == nameStringB}"); //true

    String nameStringC = new String("Amelia");
    String nameStringD = new String("Amelia");
    Console.WriteLine($"[String] == [String]: {nameStringC == nameStringD}"); //true!!

    //specjalna metoda do porównywania referencji przekazanych obiektów
    Console.WriteLine(object.ReferenceEquals(nameStringC, nameStringD)); //false!!!

    //operator is | is not - sprawdzanie typu
    int[] intArr = { 1, 2, 3 };
    Console.WriteLine($"is Array: {intArr is Array}"); //true
    Console.WriteLine($"is int[]: {intArr is int[]}"); //true
    Console.WriteLine($"is Object: {intArr is Object}"); //true - value types opakowywane do Object

    int intC = 5;
    Console.WriteLine($"intC is int: {intC is int}"); //true
    Console.WriteLine($"intC is Object: {intC is Object}"); //true

    object intObject = 10;
    Console.WriteLine($"intObject is int: {intObject is int}"); //true
    Console.WriteLine($"intObject is double: {intObject is double}"); //false

    /* zmienna tworzona jako typ object ze wszystkimi konsekwencjami
     *    brak dostępu do metod klas podrzędnych
     *    kompilator w compile-time patrzy na typ zmiennej zadeklarowanej
     *    widzi że to object a nie string - wyrzuca wyjątek - brak dostępu do metod
     * ale w pamięci zmienna zapisana automatycznie jako typ string
     *    runtime - sprawdza faktyczny typ obiektu
     *    is działa w runtime
     *    dostęp do metod sprawdzany w compile-time
     *    dlatego zwraca true dla nameObject is string
     * */

    object nameObject = "Amelia";
    Console.WriteLine($"nameObject is string: {nameObject is string}"); //true
    //Console.WriteLine(nameObject.Contains("l")); //brak dostępu do metod String

    string nameStringE = "Julia";
    Console.WriteLine($"nameStringE is string: {nameStringE is string}"); //true

    Person person = new Person();
    Employee employee = new Employee(); //dziedziczy po Person, implementuje IWork
    Console.WriteLine(person is Person); //true
    Console.WriteLine(person is Object); //true
    Console.WriteLine(person is IWork); //false

    Console.WriteLine(employee is Employee); //true
    Console.WriteLine(employee is Person); //true
    Console.WriteLine(employee is IWork); //true
    Console.WriteLine(employee is Animal); //false

    Console.WriteLine(null is Person); //false
    Console.WriteLine(null is Employee); //false
    Console.WriteLine(null is Object); //false

    string stringNull = null;
    Person personNull = null;
    Employee[] employeesNull = null;

    Console.WriteLine(stringNull is Person); //false
    Console.WriteLine(personNull is Employee); //false
    Console.WriteLine(employeesNull is Object); //false

    Object dogObject = new Animal("dog");

    //pattern matching
    //tworzy automatycznie zmienną animal
    //Animal dogAnimal = (Animal) dogObject;
    //gdy warunek sprawdzania typu false - zmienna zadeklarowana ale niezainicjalizowana - wyjątek
    if (dogObject is Animal dogAnimal)
        Console.WriteLine($"dogAnimal: {dogAnimal.Name}");

    object greetingObjectA = "hello";
    //automatycznie inicjalizuje zmienną i rzutuje do string - bez potrzeby ręcznego castowania
    //greetingObjectA.Length nie zadziała - brak dostępu do metod String
    if (greetingObjectA is string stringType) Console.WriteLine(stringType.Length);

    object greetingObjB = "hello";
    //int intType = (object) greetingObj; //takie castowanie zwróci wyjątek - bo jest niemożliwa zamiana string na int
    //zabezpieczenie przed niemożliwym castowaniem
    //jeśli object jest typu int - zainicjalizuj zmienną i rzutuj na int
    if (greetingObjB is int intType) Console.WriteLine($"object >> int: {intType}");

    //boxing
    //wszystkie value types są typu Object
    Console.WriteLine($"boxing: {"hello" is Object}"); //true
    Console.WriteLine($"boxing: {true is Object}"); //true
    Console.WriteLine($"boxing: {10 is Object}"); //true
}

{
    Console.WriteLine("\n\n#### konwertowanie typów i parsowanie ####\n\n");

    // double >> int
    //wymagane jawne castowane
    double doubleA = 5.7;
    int intA = (int)doubleA; //utrata danych
    Console.WriteLine($"double>>int: {intA}"); //5

    // int >> double
    //castowanie implicit
    int intB = 15;
    double doubleB = intB; //15.0

    //string >> int
    //cast nie działa
    string stringA = "123";
    string stringB = "123.123";
    string stringC = "test";
    int intC = int.Parse(stringA);
    //int intD = int.Parse(stringB); //wyjątek: FormatException: The input string '123.123' was not in a correct format
    //int intE = int.Parse(stringC); //wyjątek: FormatException: The input string 'test' was not in a correct format

    //bezpieczne parsowanie, automatyczne inicjalizowanie zmiennej
    //w przypadku niepowodzenia parsowania - domyślna wartość; default int: 0
    int.TryParse(stringB, out int outIntD);
    Console.WriteLine($"TryParse(): {outIntD}"); //0
    //TryParse() zwraca bool; true: powodzenie parsowania; false: niepowodzenie
    if (int.TryParse(stringA, out int outIntA)) Console.WriteLine($"TryParse(): {outIntA}"); //123 

    //double >> int
    //konwertowanie
    double doubleC = 10.55;
    int intF = Convert.ToInt32(doubleC);
    Console.WriteLine($"Convert double>>int: {intF}"); //11 - zaokrąglenie

    //int|double >>string
    int intG = 150;
    double doubleD = 0.123456789;
    Console.WriteLine($"int>>string: {intG.ToString()}");
    Console.WriteLine($"double>>string: {doubleD.ToString()}");

    //array>>List
    //cast nie działa
    int[] arrA = { 1, 2, 3 };
    List<int> listA = arrA.ToList();
    List<int> listB = new List<int>(arrA); //alternatywnie

//List>>arr
    //cast nie działa
    List<string> listC = new List<string>() { "A", "B", "C" };
    string[] arrB = listC.ToArray();

    //List>>HashSet
    //cast nie działa
    List<string> listD = ["Julia", "Amanda", "Karolina", "Karolina"];
    var setA = listD.ToHashSet();
    HashSet<string> setB = new HashSet<string>(listD); //alternatywnie
    Console.WriteLine($"List>>HashSet: {listD.Count}"); //4
    Console.WriteLine($"List>>HashSet: {setB.Count}"); //3 - bez duplikatów

    //HashSet >> List
    //cast nie działa
    HashSet<int> setC = new HashSet<int>() { 1, 2, 3, 4, 5 };
    List<int> listE = setC.ToList();
    List<int> listF = new List<int>(setC); //alternatywnie

    //array>>HashSet
    //cast nie działa
    string[] arrC = new string[] { "x", "y", "z" };
    HashSet<string> setD = arrC.ToHashSet();
    HashSet<string> setE = new HashSet<string>(arrC); //alternatywnie

    //HashSet>>array
    //cast nie działa
    HashSet<string> setF = new HashSet<string> { "x", "y", "z" };
    string[] arrD = setF.ToArray();

    //Dictionary>>List
    //cast nie działa
    //należy wybrać co chcemy mieć w kolekcji
    var scoresDictionary = new Dictionary<string, int> { { "Julia", 5 }, { "Karolina", 12 }, { "Amelia", 7 } };
    var scoresListPairsA = scoresDictionary.ToList(); //elementami listy są obiekty KeyValuePair
    var scoresListPairsB = new List<KeyValuePair<string, int>>(scoresDictionary); //alternatywnie
    var scoreListNames = scoresDictionary.Keys.ToList();
    var scoreListScores = scoresDictionary.Values.ToList();
}

{
    Console.WriteLine("\n\n#### kolekcje: List<T> ####\n\n");
    /* List<T>
     * dynamiczna tablica
     *   odpowiednik ArrayList w Java
     *   kolekcja z indeksowaniem - zachowuje kolejność
     *   rozmiar dopasowuje się automatycznie do liczby elementów
     *   pozwala na duplikaty
     *   szybki dostęp po indeksie
     *   kosztowne wstawianie/usuwanie w środku
     *
     * implementują IEnumerable<T> - można iterować foreach
     * implementują ICollection - Count(), Add(), Remove()
     * implementuje IList - indeksowanie [i]
     */

    List<string> users = new List<string> (){ "Julia", "Amelia", "Malwina", "Karolina" };
    Console.WriteLine(users[1]); //getter: Amelia

    users[2] = "Klaudia"; //setter
    Console.WriteLine(users[2]); //getter: Amelia

    //referencje po indeksach nie pozwalają na dodawanie elementów ponad aktualny rozmiar
    //users[4] = "Julia"; //System.ArgumentOutOfRangeException


    List<int> scores = [5, 4, 10, 12, 16]; //zapis skrócony
    PrintArray("List Add(): ", scores.ToArray());

    Console.WriteLine(scores.Count); //5
    Console.WriteLine(scores.Capacity); //8

    scores.Remove(10); //usuwa pierwsze wystąpienie
    scores.Remove(22); //nie wyrzuca wyjątku gdy brak takiej wartości
    PrintArray("List Remove(): ", scores.ToArray());

    scores.RemoveAt(0); //usuwa na podanym indeksie
    PrintArray("List RemoveAt(): ", scores.ToArray());

    //dodawanie wielu elementów naraz do listy
    scores.AddRange([1, 2, 3, 4, 5, 6, 7]);
    // scores.AddRange(new int[]{1,2,3,4,5,6,7}); //alternatywnie
    PrintArray("List AddRange(): ", scores.ToArray());

    scores.RemoveAll((el) => el < 10); //usuwa wszystkie wystąpienia spełniające predykat
    PrintArray("List RemoveAll(): ", scores.ToArray());

    scores.Insert(0, 9);
    scores.Insert(0, 8);
    scores.Insert(0, 7);

    //scores.Insert(10, 7); //indeks nie istnieje - wyjątek System.ArgumentOutOfRangeException
    PrintArray("List Insert(): ", scores.ToArray());

    Console.WriteLine($"List Contains(): {scores.Contains(9)}"); //true

    scores.Insert(1, 12);
    scores.Insert(3, 16);
    scores.Insert(5, 12);
    Console.WriteLine($"List IndexOf(): {scores.IndexOf(1212)}"); //-1
    Console.WriteLine($"List IndexOf(): {scores.IndexOf(12)}"); //1
    Console.WriteLine($"List LastIndexOf(): {scores.LastIndexOf(12)}"); //6

    //kopiowanie kolekcji
    List<string> names = new List<string>(users);
    List<string> employees = users.ToList(); //metoda Linq
    PrintArray("List new List<>: ", names.ToArray());
    PrintArray("List ToList(): ", employees.ToArray());

    //usuwanie wszystkich elementów
    names.Clear(); //usuwa elementy tylko z kopii
    PrintArray("List names: ", names.ToArray()); //{}
    PrintArray("List employees: ", employees.ToArray()); //bez zmian

    //iterowanie foreach
    foreach (string name in employees) Console.WriteLine(name);

    //iterowanie po indeksach
    for (int x = 0; x < employees.Count; x++) Console.WriteLine($"[{x}]: {employees[x]}");
}

{
    Console.WriteLine("\n\n#### kolekcje: HashSet<T> ####\n\n");
    /* HashSet<T>
     * zbiór unikalnych elementów
     *   odpowiednik HashSet<T> w Java
     *   brak indeksów - brak kolejności dodawania
     *   brak duplikatów
     *   szybkie wyszukiwanie; o(1)
     *   szybkie dodawanie
     * implementują IEnumerable<T> - można iterować foreach
     * implementują ICollection - Count(), Add(), Remove()
     *
     */

    HashSet<int> scores = new HashSet<int>();
    scores.Add(10);
    scores.Add(20);
    scores.Add(30);
    Console.WriteLine($"Add(): {scores.Add(40)}"); //zwraca bool; true - gdy dodano
    Console.WriteLine($"Add(): {scores.Add(40)}"); //zwraca bool; false - gdy duplikat

    Console.WriteLine($"Cotains(): {scores.Contains(40)}");
    Console.WriteLine($"Remove(): {scores.Remove(40)}"); //zwraca bool; true - gdy usunięto
    Console.WriteLine($"Remove(): {scores.Remove(45)}"); //zwraca bool; false - gdy brak elementu do usunięcia
    Console.WriteLine($"Cotains(): {scores.Contains(40)}");

    scores.Clear();
    Console.WriteLine($"Count() after Clear(): {scores.Count}"); //własność!

    //UnionWith
    HashSet<string> lettersA = new HashSet<string>() { "A", "B", "C", "D" };
    HashSet<string> lettersB = new HashSet<string>() { "C", "D", "E", "F" };
    lettersA.UnionWith(lettersB); // {A, B, C, D, E, F}
    foreach (string letter in lettersA) Console.Write(letter);
    Console.WriteLine();

    //IntersectWith
    HashSet<string> lettersC = new HashSet<string>() { "A", "B", "C", "D" };
    HashSet<string> lettersD = new HashSet<string>() { "C", "D", "E", "F" };
    lettersC.IntersectWith(lettersD); // {C, D}
    foreach (string letter in lettersC) Console.Write(letter);
    Console.WriteLine();

    //ExceptWith
    HashSet<string> lettersE = new HashSet<string>() { "A", "B", "C", "D" };
    HashSet<string> lettersF = new HashSet<string>() { "C", "D", "E", "F" };
    lettersE.ExceptWith(lettersF); // {A, B}
    foreach (string letter in lettersE) Console.Write(letter);
    Console.WriteLine();

    //SymmetricExceptWith
    HashSet<string> lettersG = new HashSet<string>() { "A", "B", "C", "D" };
    HashSet<string> lettersH = new HashSet<string>() { "C", "D", "E", "F" };
    lettersG.SymmetricExceptWith(lettersH); // {A, B, F, E} - unikalne elementy obu zbiorów
    foreach (string letter in lettersG) Console.Write(letter);
    Console.WriteLine();
}

{
    Console.WriteLine("\n\n#### kolekcje: Dictionary<K,V> ####\n\n");
    /* HashSet<T>
     * kolekcja par klucz:wartość
     *   odpowiednik HashMap<T> w Java
     *   brak indeksów - brak kolejności dodawania
     *   brak duplikatów kluczy - wartości mogą się powtarzać
     *   szybkie wyszukiwanie po kluczu; o(1)
     *   szybkie dodawanie
     * implementują IEnumerable<T> - można iterować foreach
     * implementują ICollection - Count(), Add(), Remove()
     *
     */

    Dictionary<string, int> students = new Dictionary<string, int>();
    students.Add("Julia", 1); //2 argumenty
    students.Add("Amanda", 4);
    students.Add("Karolina", 2);
    students.Add("Weronika", 8);
    students.Add("Klaudia", 6);
    //students.Add("Klaudia", 8); //dodanie duplikatu klucza wyrzuca wyjątek!!
    students["Klaudia"] = 10; //modyfikuje wartość w istniejącym kluczu
    students["Matylda"] = 5; //a gdy taka para nie istnieje - dodaje ją
    
    Console.WriteLine(students["Amanda"]); //odczytywanie wartości
    //Console.WriteLine(students["Zuzanna"]); //wyjątek - gdy brak takiego klucza

    //bezpieczne odczytywanie wartości
    if (students.ContainsKey("Klaudia")) Console.WriteLine(students["Klaudia"]);

    //do zainicjowanej zmiennej
    students.TryGetValue("Klaudia", out int studentScoreA);
    Console.WriteLine($"Klaudia: {studentScoreA}");

    //do zainicjowanej zmiennej - gdy brak takiego klucza
    //inicjuje zmienną z domyślną wartością i taką wartość zwraca
    students.TryGetValue("Amelia", out int studentScoreB);
    Console.WriteLine($"Amelia: {studentScoreB}"); //default int: 0

    //TryGetValue() zwraca true gdy klucz istnieje
    //alternatywa dla ContainsKey()
    if (students.TryGetValue("Matylda", out int studentScoreC)) Console.WriteLine($"Matylda: {studentScoreC}");

    //sprawdzanie czy istnieje klucz / wartość
    Console.WriteLine(students.ContainsKey("Matylda")); //bardzo szybkie - po Hash; o(1)
    Console.WriteLine(students.ContainsValue(4)); //wolne - iterowanie; o(n)

    foreach (var k in students.Keys) Console.WriteLine(k); //dostęp do kluczy
    foreach (var v in students.Values) Console.WriteLine(v); //dostęp do wartości
    //zamiast pełnego typu można użyć var
    foreach (KeyValuePair<string, int> pair in students) //iteracja po kolekcji zwraca KeyValuePair
    {
        //dostęp do klucza i wartości przez własność Key i Value
        Console.WriteLine($"Student: {pair.Key}; indeks: {pair.Value}");
    }

    //usuwanie elementu
    Console.WriteLine(students.Count); //6
    students.Remove("Matylda");
    Console.WriteLine(students.Count); //5
    students.Remove("Matylda"); //nie rzuca wyjątku
    Console.WriteLine(students.Count); //5
    students.Clear();
    Console.WriteLine(students.Count); //0
}

{
    Console.WriteLine("\n\n#### warunki n\n");

    int x = 10;

    //warunek musi zwrócić bool
    if (x > 5)
        Console.WriteLine("większe od 5");
    else
        Console.WriteLine("mniejsze równe 5");

    // if(0) Console.WriteLine("warunek 0"); //nielegalne
    // if(null) Console.WriteLine("warunek null"); //nielegalne
    // if("") Console.WriteLine("warunek empty string"); //nielegalne

    if (x > 5) Console.WriteLine("contidion 1");
    else if (x > 7) Console.WriteLine("contidion 2");
    else Console.WriteLine("contidion 3");

    //&& || !
    string nameA = "Amelia";
    if (nameA.Contains("a") && nameA.Length == 6) Console.WriteLine("Condition 4");
    if (nameA.Contains("b") || nameA.Length > 4) Console.WriteLine("Condition 5");
    if (!nameA.Contains("b")) Console.WriteLine("Condition 6");

    int n = 0;
    //drugi człon warunku to dzielenie przez 0
    //brak błędu - wykonywanie zatrzymuje się na 1 warunku który zwraca false
    if (n != 0 && 10 / n > 1) Console.WriteLine("Condition 7");

    //ternary operator
    int size = 5;
    string description = size > 5 ? "duży" : size > 3 ? "średni" : "mały";
}

{
    Console.WriteLine("\n\n#### switch n\n");

    int number = 2;
    switch (number)
    {
        case 1:
            Console.WriteLine("Jeden");
            break;
        case 2:
            Console.WriteLine("Dwa");
            break;
        case 3:
            Console.WriteLine("Trzy");
            break;
        case 4: //grupowanie przypadków
        case 5:
            Console.WriteLine("Cztery lub pięć");
            break;
        default:
            Console.WriteLine("Inna liczba"); // wykonuje się jeśli żaden case nie pasuje
            break; //wymagane
    }

    string word = "one";
    switch (word)
    {
        case "one":
            Console.WriteLine("jeden");
            break;
        case "two":
            Console.WriteLine("dwa");
            break;
        case "three":
            Console.WriteLine("trzy");
            break;
    }

    //sprawdzanie typów za pomocą switch
    object o = 0.85;
    switch (o)
    {
        case int i:
            Console.WriteLine($"switch int: {i}");
            break;
        case string s:
            Console.WriteLine($"switch string: {s}");
            break;
        case null:
            Console.WriteLine($"switch null: {null}");
            break;
        case double d:
            Console.WriteLine($"switch double: {d}");
            break;
        default:
            Console.WriteLine($"switch other type");
            break;
    }

    object size = 0.125;
    switch (size)
    {
        case 0:
            Console.WriteLine($"switch 0");
            break;
        //dodatkowe warunki
        //konstrukcja - [typ] [nazwa_zmiennej] when [warunki]
        case int i when i > 0:
            Console.WriteLine($"switch całkowita dodatnia: {i}");
            break;
        case int i when i < 0:
            Console.WriteLine($"switch całkowita ujemna: {i}");
            break;
        case double d when d > 0:
            Console.WriteLine($"switch ułamek dodatni: {d}");
            break;
        case double d when d < 0:
            Console.WriteLine($"switch ułamek ujemny: {d}");
            break;
        default:
            Console.WriteLine($"switch other value");
            break;
    }

    //switch expression
    int height = 182;
    string result = height switch
    {
        > 200 => "bardzo wysoki",
        > 180 => "wysoki",
        > 160 => "średni",
        _ => "niski" //default
    }; //wymagany średnik

    //switch expression z typami
    object val = 1.23;
    int parsed = val switch
    {
        int i => i, //int zwracamy
        double d => Convert.ToInt32(d), //double konwertujemy z zaokręgleniem
        string s => int.TryParse(s, out int res) ? res : 0, //string próba parsowania lub 0
        null => 0, //0
        _ => 0 //cokolwiek innego: 0
    };
    Console.WriteLine($"switch parser: {parsed}");
}


{
    Console.WriteLine("\n\n#### pętle n\n");

    int iterator = 0;
    while (iterator < 5)
    {
        Console.WriteLine($"Iterate: {iterator++}");
    }

    string? input;
    while ((input = Console.ReadLine()) != "exit") //każda iteracja to jedno wywołanie ReadLine
    {
        Console.WriteLine($"User message: {input}");
    }

    string? command;

    do //wykonuje się przed sprawdzeniem warunku
    {
        Console.WriteLine("Podaj komendę (exit aby wyjść):");
        command = Console.ReadLine();
    } while (command != "exit");

    for (int x = 0; x < 30; x++)
    {
        if (x > 3 && x < 7) continue;
        else if (x == 12) break;
        Console.WriteLine($"for with break|continue [x]: {x}");
    }

    //foreach - działa dla kolekcji implementujących IEnumerable
    int[] arr = { 1, 2, 3 };
    foreach (int i in arr) Console.WriteLine($"Array: {i}");

    List<string> names = new List<string>() { "Alicja", "Karolina", "Liliana", "Weronika", "Marcelina" };
    foreach (string name in names) Console.WriteLine($"List: {name}");

    HashSet<double> scores = [0.5, 0.78, 0.91, 0.44, 0.43];
    foreach (double score in scores) Console.WriteLine($"HashSet: {score}");

    var students = new Dictionary<string, int> { { "Alicja", 4 }, { "Malwina", 5 }, { "Julia", 7 } };
    foreach (var item in students) Console.WriteLine($"Dictionary pair: [{item.Key}|{item.Value}]");
    foreach (var name in students.Keys) Console.WriteLine($"Dictionary name: {name}");
    foreach (var score in students.Values) Console.WriteLine($"Dictionary score: {score}");

    //string też implementuje IEnumerable
    string description = "test";
    foreach (char letter in description)
    {
        Console.WriteLine($"Letter: {letter}");
        if (letter == 's') break; //break|continue dostępne również w foreach
    }
}

{
    Console.WriteLine("\n\n#### typy anonimowe n\n");
    /* umożliwiają tworzenie obiektów bez definiowania klasy
     * anonimowe - brak klasy
     * definiowanie pól o różnych typach
     * brak możliwości definiowania metod
     * jest immutable/read-only
     *   nie można modyfikować zmiennej
     *   nie można modyfikować pól w samym obiekcie
     */

    //deklarowane jako var
    //ponieważ typ jest anonimowy (generowany przez kompilator)
    var person = new { name = "Alicja", age = 25 };

    //dostęp do pól tak jak w instancji klasy
    Console.WriteLine(person.name); //Alicja
    Console.WriteLine(person.age); //25

    //modyfikacja bez zmiany struktury obiektu
    var employee = new { name = "Amanda", salary = 4700 };
    employee = new { name = "Karolina", salary = 6700 };

    //modyfikacja ze zmianą struktury obiektu - nielegalna
    // employee = new { name = "Julia", experience = 10 };

    //niemodyfikowalne pola - nie można edytować pól
    //employee.name = "Alicja"; //błąd kompilacji: immutable property name

    //typ anonimowy powstaje dla danego zestawu pól
    //mają identyczną strukturę: nazwa własności + typ własności + kolejność
    var animalA = new { name = "dog" };
    var animalB = new { name = "dog" };
    var animalC = new { name = "dog", age = 6 };
    var animalD = new { name = "dog", age = 8 };
    var animalE = new { age = 8, name = "dog" };
    Console.WriteLine($"Anonymous types equality: {animalA.GetType()}"); //A == B
    Console.WriteLine($"Anonymous types equality: {animalB.GetType()}");
    Console.WriteLine($"Anonymous types equality: {animalC.GetType()}"); //C == D
    Console.WriteLine($"Anonymous types equality: {animalD.GetType()}");
    Console.WriteLine($"Anonymous types equality: {animalE.GetType()}"); //E != C|D - odmienna kolejność własności

    //przypisywanie wartości do pól w typie anonimowym
    string dogName = "Adam";
    var dogObject = new { Name = dogName, age = 10 };

    //skrócona konstrukcja
    //nazwy zmiennych użyte jako nazwy pól w nowym obiekcie anonimowym
    string surname = "Adamska";
    string name = "Wiktoria";
    int age = 25;
    var hrEmployee = new { name, surname, age };
    Console.WriteLine($"HR employee: {hrEmployee.name} {hrEmployee.surname}; age:  {hrEmployee.age}");
}

{
    Console.WriteLine("\n\n#### extension methods n\n");
    /* metody dodane do dowolnego typu danych - bez modyfikowania ich klas
     * extension methods musimy zdefiniować w klasie statycznej jako metody statyczne
     * pierwszy argument wskazuje na typ który rozszerzamy
     * patrz: StringExtensions.cs
     */

    string IndexNumA = "s1234";
    string IndexNumB = "s12345";
    Console.WriteLine(IndexNumA.CzyPoprawnyIndeks()); //wywołanie extension method z klasy StringExtensions
    Console.WriteLine(IndexNumB.CzyPoprawnyIndeks()); //true

    string word = "test";
    Console.WriteLine(word.Powiel(3)); //extension method z argumentem

    List<string> names = new List<string>() { "Karolina", "Amelia", "Julia" };
    names.Greet(); //extension method na kolekcji implementującej IEnumerable
}


{
    Console.WriteLine("\n\n#### daty i czas n\n");
    /* Typy:
     *   DateTime - data + czas
     *   DateOnly - sama data, bez godziny
     *   TimeOnly - sama godzina, bez daty
     *   TimeSpan - odstęp czasu / różnica między datami
     * Obiekty dat DateTime, DateOnly, TimeOnly, TimeSpan są:
     *   immutable
     *     obiekt daty jest niemodyfikowalny
     *     wywoływanie metod AddDays(), AddMonths(), itd. - zwraca nowy obiekt daty
     *   value type (struct)
     */

    //WriteLine automatycznie wywołuje ToString()
    DateTime now = DateTime.Now;
    Console.WriteLine($"DateTime.Now: {now}"); //30.04.2026 19:13:57

    DateTime today = DateTime.Today;
    Console.WriteLine($"DateTime.Today: {today}"); //1.05.2026 00:00:00

    DateTime dateA = new DateTime(2026, 4, 30); //rok, miesiąc, dzień
    Console.WriteLine($"dateA: {dateA}");

    DateTime dateTimeA = new DateTime(2026, 4, 30, 14, 30, 0); //rok, miesiąc, dzień, godziny, minuty, sekundy
    Console.WriteLine($"dateTimeA: {dateTimeA}");

    //ToString()
    //DateTime przeciąża metodę ToString() z Object
    //wywołanie ToString() bez argumentów - wynik zależy od ustawień regionalnych, języka, itd.
    Console.WriteLine($"{now:yyyy-MM-dd}");


    //pobieranie wartości z daty
    Console.WriteLine($"Year: {now.Year}");
    Console.WriteLine($"Month: {now.Month}");
    Console.WriteLine($"Day: {now.Day}");
    Console.WriteLine($"Hour: {now.Hour}");
    Console.WriteLine($"Minute: {now.Minute}");
    Console.WriteLine($"Second: {now.Second}");
    Console.WriteLine($"DayOfWeek: {now.DayOfWeek}");
    Console.WriteLine($"DayOfYear: {now.DayOfYear}");

    //dodawanie i odejmowanie czasu
    //metoda zwraca nowy obiekt DateTime - nie modyfikujemy 
    DateTime baseDate = new DateTime(2026, 5, 1, 12, 30, 0);
    Console.WriteLine($"Base date: {baseDate}");
    Console.WriteLine($"AddDays(10): {baseDate.AddDays(10)}");
    Console.WriteLine($"AddDays(-10): {baseDate.AddDays(-10)}"); //ujemne wartości - odejmuje
    Console.WriteLine($"AddMonths(2): {baseDate.AddMonths(2)}");
    Console.WriteLine($"AddYears(1): {baseDate.AddYears(1)}");
    Console.WriteLine($"AddHours(5): {baseDate.AddHours(5)}");
    Console.WriteLine($"AddHours(-2): {baseDate.AddHours(-2)}");
    Console.WriteLine($"AddMinutes(5): {baseDate.AddMinutes(5)}");
    Console.WriteLine($"Base date: {baseDate}"); //immutable - pozostaje bez zmian!

    //ta operacja nic nie zmienia
    //baseDate pozostaje ten sam
    //brak przypisania zwracanej waratości do zmiennej
    baseDate.AddDays(10);

    //value type
    DateTime dateTimeB = new DateTime(2026, 1, 1);
    DateTime dateTimeC = dateTimeB; //brak referencji - tworzy się kopia dateTimeB jako nowy obiekt

    dateTimeC = dateTimeC.AddYears(1); //tu też tworzy się nowy obiekt który nadpisuje dateTimeC
    //powstały dwie niezależne kopie
    Console.WriteLine(dateTimeB); // 2026
    Console.WriteLine(dateTimeC); // 2027


    //porównywanie dat
    DateTime dateC = new DateTime(2026, 1, 1);
    DateTime dateD = new DateTime(2026, 12, 31);
    DateTime dateE = new DateTime(2026, 12, 31, 0, 0, 0);

    Console.WriteLine(dateC < dateD); // true
    Console.WriteLine(dateC > dateD); // false
    Console.WriteLine(dateC == dateD); // false
    Console.WriteLine(dateC != dateD); // true
    Console.WriteLine(dateD == dateE); // true
    Console.WriteLine(DateTime.Now > dateC); // true
    Console.WriteLine(dateC.ToString(@"yyyy MMMM dd HH:mm:ss"));
    //TimeSpan
    //obiekt reprezentujący okres czasu
    TimeSpan timeSpanA = new TimeSpan(1, 2, 30, 15); // 1 dzień, 2godz, 30min, 15sek
    Console.WriteLine($"TimeSpan: {timeSpanA}"); //1.02:30:15
    Console.WriteLine(
        $"TimeSpan: {timeSpanA.ToString(@"hh\:mm")}"); //02:30 - wymagany specjalny format @"" i znaki ucieczki
    Console.WriteLine(
        $"TimeSpan: {timeSpanA.ToString(@"d\.hh\:mm")}"); //1.02:30 - wymagany specjalny format @"" i znaki ucieczki


    Console.WriteLine($"TimeSpan.Days: {timeSpanA.Days}"); //1 - część składowa TimeSpan
    Console.WriteLine($"TimeSpan.Hours: {timeSpanA.Hours}"); //2
    Console.WriteLine($"TimeSpan.Minutes: {timeSpanA.Minutes}"); //30
    Console.WriteLine($"TimeSpan.Seconds: {timeSpanA.Seconds}"); //15
    Console.WriteLine($"TimeSpan.TotalDays: {timeSpanA.TotalDays}"); //1,104 - czyli cały okres wyrażony w dniach
    Console.WriteLine($"TimeSpan.TotalHours: {timeSpanA.TotalHours}"); //26,5
    Console.WriteLine($"TimeSpan.TotalMinutes: {timeSpanA.TotalMinutes}"); //1590,25
    Console.WriteLine($"TimeSpan.TotalSeconds: {timeSpanA.TotalSeconds}"); //95415


    //TimeSpan - jako różnica między datami
    //Odejmowanie DateTime - DateTime zwraca TimeSpan
    //operator (-) jest przeciążony
    //pod spodem wywołuje się metoda: end - start >> DateTime.op_Subtraction(DateTime, DateTime)
    //przyjmuje argumenty DateTime >> zwraca TimeSpan

    DateTime dateTimeF = new DateTime(2026, 4, 1);
    DateTime dateTimeG = new DateTime(2026, 4, 30);
    TimeSpan diffA = dateTimeG - dateTimeF;

    Console.WriteLine($"Różnica w dniach: {diffA.Days}");
    Console.WriteLine($"Różnica w godzinach: {diffA.TotalHours}");
    Console.WriteLine($"Różnica w minutach: {diffA.TotalMinutes}");

    DateTime dateTimeH = new DateTime(2026, 5, 15, 12, 30, 0);
    DateTime dateTimeI = new DateTime(2026, 5, 15, 12, 45, 30);
    TimeSpan diffB = dateTimeH - dateTimeI; //od wcześniejszej odejmujemy późniejszą

    Console.WriteLine($"Różnica w dniach: {diffB.Days}"); //0
    Console.WriteLine($"Różnica w godzinach: {diffB.TotalHours}"); //-0,25
    Console.WriteLine($"Różnica w minutach: {diffB.TotalMinutes}"); //-15,5
    Console.WriteLine($"Różnica w sekundach: {diffB.TotalSeconds}"); //-930


    //dodawanie DateTime + DateTime - nie ma sensu - nie jest dozwolone

    //dodawanie DateTime + TimeSpan
    //operator (+) jest przeciążony
    //pod spodem wywołuje się metoda: date + span >> DateTime.op_Addition(DateTime, TimeSpan)
    //przyjmuje argumenty DateTime, TimeSpan >> zwraca DateTime

    TimeSpan timeSpanB = new TimeSpan(2, 30, 0); // 2h 30min 0s
    DateTime meetingStart = new DateTime(2026, 4, 30, 10, 0, 0);
    DateTime meetingEnd = meetingStart + timeSpanB;

    Console.WriteLine($"Start: {meetingStart}"); //10:00
    Console.WriteLine($"End: {meetingEnd}"); //12:30

    //ToString()

    DateTime dateTimeJ = new DateTime(2026, 4, 30, 14, 5, 9);

    Console.WriteLine(dateTimeJ.ToString()); //domyślny format systemowy: 30.04.2026 14:05:09
    Console.WriteLine(dateTimeJ.ToString("yyyy-MM-dd")); //2026-04-30
    Console.WriteLine(dateTimeJ.ToString("dd.MM.yyyy")); //30.04.2026
    Console.WriteLine(dateTimeJ.ToString("dd MMMM yyyy")); //30 kwietnia 2026
    Console.WriteLine(dateTimeJ.ToString("yy")); //26
    Console.WriteLine(dateTimeJ.ToString("MMM")); //kwi
    Console.WriteLine(dateTimeJ.ToString("ddd")); //czw.
    Console.WriteLine(dateTimeJ.ToString("dddd")); //czwartek
    Console.WriteLine(dateTimeJ.ToString("HH:mm")); //14:05
    Console.WriteLine(dateTimeJ.ToString("yyyy-MM-dd HH:mm:ss")); // 2026-04-30 14:05:09

    //String >> DateTime
    string correctDateA = "2026-04-30";
    string correctDateB = "2026-04-30 15:22";
    string correctDateC = "15.04.2026";
    string correctDateD = "15.04.2026 17:35:09";
    string incorrectDate = "test";

    Console.WriteLine($"Parsed date: {DateTime.Parse(correctDateA)}");
    Console.WriteLine($"Parsed date: {DateTime.Parse(correctDateB)}");
    Console.WriteLine($"Parsed date: {DateTime.Parse(correctDateC)}");
    Console.WriteLine($"Parsed date: {DateTime.Parse(correctDateD)}");
    //System.FormatException: The string 'test' was not recognized as a valid DateTime
    //Console.WriteLine($"Parsed date: {DateTime.Parse(incorrectDate)}"); 

    //gdy nieudane parsowanie TryParse zwrac false bez wyrzucania wyjątku
    if (DateTime.TryParse(correctDateA, out DateTime parsedCorrect))
        Console.WriteLine($"TryParse: {parsedCorrect}");

    if (DateTime.TryParse(incorrectDate, out DateTime parsedIncorrect))
        Console.WriteLine($"TryParse: {parsedIncorrect}");


    //ParseExact()
    string stringTimeA = "30/04/2026 godz: 14:55";
    DateTime parsedExact = DateTime.ParseExact(
        stringTimeA,
        "dd/MM/yyyy 'godz:' HH:mm", //schemat przekazywania daty, wszelkie dodatki w apostrofach
        CultureInfo.InvariantCulture
    );

    Console.WriteLine($"ParseExact: {parsedExact}"); //30.04.2026 14:55:00

    //kilka dopuszczalnych formatów w tablicy
    string[] validFormats =
    {
        "dd.MM.yyyy 'godz:' HH:mm",
        "dd.MM.yyyy HH:mm",
        "dd/MM/yyyy HH:mm"
    };

    //CultureInfo.InvariantCulture - format ustandaryzowany - niezależny od ustawień systemowych/regionalnych
    Console.WriteLine(
        $"ParseExact(): {DateTime.ParseExact("22.03.2026 godz: 15:55", validFormats, CultureInfo.InvariantCulture)}");
    Console.WriteLine(
        $"ParseExact(): {DateTime.ParseExact("03.12.2026 08:32", validFormats, CultureInfo.InvariantCulture)}");
    Console.WriteLine(
        $"ParseExact(): {DateTime.ParseExact("30/04/2026 14:55", validFormats, CultureInfo.InvariantCulture)}");

    //bez wyrzucania wyjątków
    if (DateTime.TryParseExact(
            "31.03.2026", "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime exactDate)
       ) Console.WriteLine($"TryParseExact OK: {exactDate}");


    //DateOnly
    DateOnly dateOnlyA = new DateOnly(2026, 4, 30); //rok, miesiąc, dzień
    Console.WriteLine($"DateOnly: {dateOnlyA}");

    //dzisiejsza data jako DateOnly
    //konwertowanie DateTime >> DateOnly
    DateOnly dateOnlyB = DateOnly.FromDateTime(DateTime.Now); //lub DateTime.Today
    Console.WriteLine($"Today DateOnly: {dateOnlyB}");

    Console.WriteLine(dateOnlyB.AddDays(1)); //dodawanie dni
    Console.WriteLine(dateOnlyB.AddMonths(1)); //dodawanie miesięcy
    Console.WriteLine(dateOnlyB.AddYears(1)); //dodawanie lat

    //konwertowanie DateOnly >> DateTime
    //podajemy dodatkowo czas jako TimeOnly
    DateTime dateTimeK = dateOnlyB.ToDateTime(new TimeOnly(12, 30));

    //TimeOnly
    TimeOnly timeOnlyA = new TimeOnly(14, 30, 0);
    Console.WriteLine($"TimeOnly: {timeOnlyA}"); //14:30

    //można wywoływać metody łańcuchowo
    Console.WriteLine($"Later: {timeOnlyA.AddHours(2).AddMinutes(15)}"); //16:45 
    Console.WriteLine(timeOnlyA.ToString("HH-mm-ss")); //14-30-00
}

{
//######################################
    Console.WriteLine("-------- Wyrażenia lambda --------");
//######################################

    //lambda: (string val) => val.Length == 0
    //lambdę przypisujemy do zmiennej typu Func|Action
    //Func<> to delegat który przyjmuje od 0 do 16 parametrów i zwraca wartość
    //Action<> to delegat który przyjmuje od 0 do 16 parametrów i nic nie zwraca

    //Func<string, bool> - 1 parametr typu string oraz zwracana wartość typu bool
    Func<string, bool> czyPusty = (string val) => val.Length == 0; //skrócona postać { return val.Length == 0 }

    //Action<string> - 1 parametru typu string oraz void
    //typ parametru w lambda jest redundant - wskazany już w typie zmiennej
    //użycie słowa kluczowego return wyrzuci wyjątek - podobnie jak w metodzie void
    Action<string>
        powitanie = (string name) =>
            Console.WriteLine($"Hello, {name}!"); //skrócona postać { Console.WriteLine($"Hello, {name}!"); }

    //kompilator sam rozpoznaje Func|Action - sprawdzając czy lambda coś zwraca
    var czyPoprawnyMail = (string mail) => mail.Contains("@");
}


{
    //######################################
    Console.WriteLine("-------- Enum --------");
    //######################################

    /* enum to typ - podobnie jak klasa
     * można go zdefiniować:
     * jako enum top-level z modyfikatorem: public|internal
     * jako enum zagnieżdżony w klasie z modyfikatorem: public|internal|protected|private
     */

    Employee employeeA = new Employee();
    employeeA.Name = "Alicja";
    employeeA.EmployeeStatus = Employee.Status.Retired; //publiczny enum zagnieżdżony w klasie

    Console.WriteLine(Employee.Status.Retired.ToString()); //Retired
    Console.WriteLine((int)Employee.Status.Retired); //pobranie wartości int przez rzutowanie

    string[] statusNames = Enum.GetNames(typeof(Employee.Status)); //["Employed","Dismissed","Retired"]
    foreach (string name in statusNames) Console.WriteLine($"Employee.Status: {name}");

    var statusValues = Enum.GetValues(typeof(Employee.Status)); //[Status.Employeed, Status.Dismissed, Status.Retired]
    foreach (var val in statusValues) Console.WriteLine($"Employee.Status: {val}");

    //zwraca wartość enum na podstawie wartości string
    //gdy brak takiej wartości - wyjątek
    var status = Enum.Parse<Employee.Status>("Employeed"); //Status.Employeed

    //parsowanie bez wyrzuvcania wyjątków
    if (Enum.TryParse<Employee.Status>("Employeed", out Employee.Status st))
        Console.WriteLine(st);
}

{
    //######################################
    Console.WriteLine("-------- Struct --------");
    //######################################

    /* struct to typ wartościowy - podczas gdy klasa to typ referencyjny
     * w C# wszystko jest typem - struct albo class
     * wszystkie value types w C# są strukturami - struct
       * int | double | bool | decimal | DateTime | TimeSpan
       * dlatego te typy zachowują się identycznie - np. przy kopiowaniu, brak null
     * wszystkie reference types w C# są strukturami - class
     * struct nie dziedziczy ani po klasie ani po innym struct
     * struct może implementować interfejsy
     * struct może zawierać:
       * pola (również statyczne)
       * properties
       * metody (również statyczne)
       * konstruktor
     * zastosowanie
       * gdy typ jest mały i prosty
       * gdy typ nie ma tożsamości a jedynie reprezentuje jakąś wartość
    */
    
    //inicjalizacja tak jak w klasie
    Point p1 = new Point(3, 4);
    Point p2 = p1; //tworzy się kopia obiektu - a nie przepisanie referencji

    //przypisujemy wartość tylko do p2 - jako odrębnego obiektu
    //p1 pozostaje niezmieniony
    p2.X = 100; 

    Console.WriteLine(p1.X); // 3
    Console.WriteLine(p2.X); // 100

    //typ struct jest typem wartościowym więc nie może być null jak typy referencyjne
    //chyba że Point? - podobnie jak int? bool? itd.
    Point? p3 = null;

    //to NIE JEST struct
    //to anonimowa klasa referencyjna tworzona przez kompilator
    //anonimowy typ
    /* typ anonimowy
       * TO NIE STRUCT
       * cechy:
         * nie ma nazwy (struct ma)
         * jest reference type (struct value type)
         * tylko pola (struct pola, petody, properties, konstructor)
         * immutable (struct mutable|immutable)
         * stosowany jako obiekt tymczasowy
     */
    var person = new { Imie = "Paweł", Wiek = 20 };

    DateTime dataA = DateTime.Now; //to property {get;} w struct DateTime
    dataA.AddDays(10); //to metoda w struct DateTime

    int x = 5;

    x.ToString();     //metoda w struct int
    x.CompareTo(10);  //metoda w struct
    x.GetHashCode(); //metoda dziedziczona z Object
}

static void PrintArray<T>(string msg, T[] array)
{
    Console.WriteLine($"{msg}{string.Join(", ", array)}");
}

interface IWork
{
}

class Person
{
    public string Name { get; set; }
}

class Employee : Person, IWork
{
//property typu enum - Status
    public Status EmployeeStatus { get; set; } = Status.Employed;

//enum zagnieżdżony w klasie - z dostępem z zewnątrz
//gdy inne metody publiczne mają parametry typu enum
//enum musi mieć co najmniej taki modyfiktor jak ta metoda
    public enum Status
    {
        Employed = 0, //przypisywanie wartości
        Dismissed = 1,
        Retired = 2,
    }
}

class Animal
{
    public string Name { get; set; }

    public Animal(string name)
    {
        Name = name;
    }
}

/* top-level struct może być: public|internal
 * zagnieżdżony struct może być public|internal|protected|private
 * pola/properties/metody struct mają modyfikatory jak w klasie
 * struct nie dziedziczy - ale może implementować interfejs
 * struct nie może być abstract | static | sealed
 * czyli służy do prostego tworzenia instancji
   * nie dziedziczy więc blokowanie dziedziczenia bez sensu
   * blokowanie tworzenia instancji - struct traci cel zastosowania
 */
public struct Point: IWork
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public double DistanceFromZero()
    {
        return Math.Sqrt(X * X + Y * Y);
    }
}



