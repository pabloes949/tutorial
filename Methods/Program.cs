{
    //######################################
    Console.WriteLine("\n\n-------- Array --------");
    //######################################

    /* Array to klasa bazowa, która dostarcza metody */

    int[] arrA = { 8, 2, 6, 4, 9, 1 };
    PrintArray("Array: ", arrA);

    Array.Sort(arrA);
    PrintArray("Sorted: ", arrA);

    Array.Reverse(arrA);
    PrintArray("Reversed: ", arrA);
    
    string[] arrB = { "Julia", "Amelia", "Malwina", "Matylda", "Wiktoria", "Amelia" };
    Console.WriteLine(Array.IndexOf(arrB, "Amelia")); //1
    Console.WriteLine(Array.LastIndexOf(arrB, "Amelia")); //5

    string[] arrC = new string[3];
    Array.Copy(arrB, arrC, 3); //arrB.Length: liczba elementów do skopiowania
    PrintArray("Copy: ", arrC);

    double[] arrD = { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0 };
    Array.Clear(arrD);
    PrintArray("Clear: ", arrD); //zastępowane wartościami domyślnymi; double: 0.0

    string?[] arrE = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };
    Array.Clear(arrE, 3, 2); //dodatkowe parametry: [1] od indeksu; [2] liczba elementów
    //string default value: null - bo typ referencyjny
    Console.WriteLine(arrE[4] == null);
    PrintArray("Clear: ", arrE); //Console.WriteLine wyświetla null jako nic - ""

    Array.Fill(arrE, "X");
    PrintArray("Fill: ", arrE);

    int[] arrF = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    Console.WriteLine("Exists: " + Array.Exists(arrF, x => x == 3));
    Console.WriteLine("Exists: " + Array.Exists(arrF, x => x > 5));
    Console.WriteLine("Exists: " + Array.Exists(arrF, x => x > 10));

    //szuka pierwszego elementu który spełnia warunek
    //gdy nie znajdzie - zwraca wartość domyślną danego typu
    Console.WriteLine("Find: " + Array.Find(arrF, x => x == 3)); //3
    Console.WriteLine("Find: " + Array.Find(arrF, x => x > 5)); //6
    Console.WriteLine("Find: " + Array.Find(arrF, x => x > 10)); //0; int default: 0


    //wymaga typu tablicy - do której zwraca wyszukane elementy
    //zwraca pustą tablicę gdy brak elementów spełniających predykat
    PrintArray("Find all: ", Array.FindAll(arrF, x => x == 3)); // {3}
    PrintArray("Find all: ", Array.FindAll(arrF, x => x > 5)); // {6, 7, 8, 9, 10}
    PrintArray("Find all: ", Array.FindAll(arrF, x => x > 10)); // {}
}

{
    //######################################
    Console.WriteLine("\n\n-------- String --------");
    //######################################

    //Contains()
    //sprawdza czy tekst zawiera podany fragment
    //zwraca bool
    string txtA = "hello world";
    Console.WriteLine($"Contains: {txtA.Contains("world")}"); // true
    Console.WriteLine($"Contains: {txtA.Contains("World")}"); // false - case-sensitive
    Console.WriteLine($"Contains: {"hello world".Contains("world")}"); //true - można robić bezpośrednio na literale

    //StartsWith(), EndsWith()
    //sprawdza czy wartość zaczyna/kończy się danym ciągiem znaków
    //zwraca bool
    Console.WriteLine($"StartsWith: {txtA.StartsWith("he")}"); //true
    Console.WriteLine($"StartsWith: {txtA.StartsWith('h')}"); //true - przyjmuje też char
    Console.WriteLine($"StartsWith: {txtA.StartsWith("HE")}"); //false - case-sensitive
    Console.WriteLine($"EndsWith: {txtA.EndsWith("world")}"); //true
    Console.WriteLine($"EndsWith: {txtA.EndsWith("D")}"); //false - case-sensitive

    //IndexOf()
    //zwraca pozycję pierwszego wystąpienia
    //zwraca -1 gdy brak wartości
    Console.WriteLine($"IndexOf:{txtA.IndexOf("l")}"); // 2
    Console.WriteLine($"IndexOf:{txtA.IndexOf("L")}"); // -1 case-sensitive 
    Console.WriteLine($"IndexOf:{txtA.IndexOf('o')}"); // 4 - char
    Console.WriteLine($"IndexOf:{txtA.IndexOf("test")}"); // -1

    //określenie trybu porównania
    Console.WriteLine($"IndexOf:{txtA.IndexOf("L", StringComparison.OrdinalIgnoreCase)}"); //2 


    //Substring()
    //string Substring(int start, int length)
    //zwraca fragment o danej długości z danej pozycji
    Console.WriteLine($"Substring:{txtA.Substring(6, 5)}"); //world

    //Replace()
    //string Replace(string oldValue, string newValue)
    //zamienia wszystkie wystąpienia danej frazy na nową frazę
    //string jest immutable - zawsze zwraca zmodyfikowaną kopię
    Console.WriteLine($"Replace:{txtA.Replace('l', 'L')}"); //heLLo worLd
    Console.WriteLine($"Replace:{txtA.Replace("wo", "WO")}"); //heLLo WOrLd

    //Split()
    //string[] Split(char separator)
    //dzieli string na tablicę substring'ów na podstawie danego separatora
    //string jest immutable - zawsze zwraca zmodyfikowaną kopię
    string txtB = "text,separated,with,commas";
    PrintArray("Split(): ", txtA.Split(' ')); //[hello, world]
    PrintArray("Split(): ", txtB.Split(',')); //[text, separated, with, commas]

    //Join - static
    //string Join(string separator, string[] values)
    //łączy elementy tablicy w jednen string, oddzielone separatorem
    //string jest immutable - zawsze zwraca zmodyfikowaną kopię
    string resultA = string.Join("-", new[] { "a", "b", "c", "d" });
    Console.WriteLine($"resultA: {resultA}");

    //Trim(), TrimStart(), TrimEnd()
    //usuwa białe znaki
    //string jest immutable - zawsze zwraca zmodyfikowaną kopię
    string txtC = " test";
    string txtD = "test     ";
    string txtE = "  test   ";

    Console.WriteLine($"Trim: [{txtC.Trim()}] [{txtC.TrimStart()}] [{txtC.TrimEnd()}]");
    Console.WriteLine($"Trim: [{txtD.Trim()}] [{txtD.TrimStart()}] [{txtD.TrimEnd()}]");
    Console.WriteLine($"Trim: [{txtE.Trim()}] [{txtE.TrimStart()}] [{txtE.TrimEnd()}]");

    //ToLower(), ToUpper()
    //string jest immutable - zawsze zwraca zmodyfikowaną kopię
    string txtF = "Julia";
    Console.WriteLine($"ToLower(): {txtF.ToLower()}"); //julia
    Console.WriteLine($"ToUpper(): {txtF.ToUpper()}"); //JULIA

    //Equals()
    //porównuje wartości stringów
    Console.WriteLine($"Equals: {"julia".Equals("julia")}"); //true
    Console.WriteLine($"Equals: {"JULIA".Equals("julia")}"); //false - case-sensitive
    Console.WriteLine($"Equals: {'a'.Equals('a')}"); //true

    //Compare - static
    //porównuje kolejność leksykograficzną wartości
    //wartość dodatnia - gdy pierwsza wartość większa od drugiej
    //wartość ujemna - gdy pierwsza wartość mniejsza od drugiej
    Console.WriteLine($"Compare() a-b: {string.Compare("a", "b")}"); // < 0
    Console.WriteLine($"Compare() b-a: {string.Compare("b", "a")}"); // > 0
    Console.WriteLine($"Compare() b-a: {string.Compare("a", "a")}"); // 0
    Console.WriteLine($"Compare() b-a: {string.Compare("C", "a")}"); // > 0
    Console.WriteLine($"Compare() b-a: {string.Compare("a", "X")}"); // < 0
    //możliwe tryby porównywania
    Console.WriteLine($"Compare() b-a: {string.Compare("b", "B", StringComparison.OrdinalIgnoreCase)}"); // 0

    //IsNullOrEmpty(), IsNullOrWhiteSpace - static
    string txtG = "test";
    string txtH = "";
    string txtI = "  ";
    string txtJ = null;
    Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(txtG)}"); //false
    Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(txtH)}"); //true
    Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(txtI)}"); //false
    Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(txtJ)}"); //true
    Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(txtG)}"); //fals
    Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(txtH)}"); //true - również gdy empty
    Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(txtI)}"); //true
    Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(txtJ)}"); //true


    //Length - property
    Console.WriteLine($"Length: {txtG.Length}"); //4
    Console.WriteLine($"Length: {txtH.Length}"); //0
    Console.WriteLine($"Length: {txtI.Length}"); //2
}

{
    //######################################
    Console.WriteLine("\n\n-------- Math --------");
    //######################################

    //zwraca wartość absolutną
    Console.WriteLine(Math.Abs(-10)); //10
    Console.WriteLine(Math.Abs(15)); //15
    Console.WriteLine(Math.Abs(-.5)); //.5

    Console.WriteLine(Math.Min(4, 33)); //4
    Console.WriteLine(Math.Max(0.00005, 0.00001)); //0.00005

    Console.WriteLine(Math.Min(-4, -33)); //-33
    Console.WriteLine(Math.Max(-0.00005, -0.00001)); //-0.00001

    //zaokrągla ze wskazaniem liczby miejsc po przecinku
    Console.WriteLine(Math.Round(1.3456, 3)); //1.346
    Console.WriteLine(Math.Round(20.3456, 2)); //20.35
    Console.WriteLine(Math.Round(150.3456, 1)); //150.3
    //brak drugiego argumentu - domyślnie: 0
    Console.WriteLine(Math.Round(150.3456)); //150 - do liczb całkowitych

    //ucina część dziesiętną
    Console.WriteLine(Math.Truncate(150.1234)); //150
    Console.WriteLine(Math.Truncate(150.9876)); //150


    Console.WriteLine(Math.Ceiling(150.3456)); //151
    Console.WriteLine(Math.Floor(150.3456)); //150

    Console.WriteLine(Math.Pow(2, 2)); //4
    Console.WriteLine(Math.Pow(5, 2)); //25
    Console.WriteLine(Math.Pow(2, 8)); //256

    Console.WriteLine(Math.Sqrt(25)); //5
    Console.WriteLine(Math.Sqrt(3)); //1.73
    Console.WriteLine(Math.Sqrt(2)); //1.41

    //ogranicza wartość do wskazanego zakresu
    //jeśli liczba jest w zakresie - nie zmienia jej
    Console.WriteLine(Math.Clamp(17, 5, 10)); //10
    Console.WriteLine(Math.Clamp(3, 5, 10)); //5
    Console.WriteLine(Math.Clamp(7.77, 5, 10)); //7.77
}

{
    //######################################
    Console.WriteLine("\n\n-------- int | double | decimal --------");
    //######################################

    //MinValue, MaxValue - properties
    Console.WriteLine(int.MaxValue);
    Console.WriteLine(int.MinValue);

    Console.WriteLine(double.MaxValue);
    Console.WriteLine(double.MinValue);

    Console.WriteLine(decimal.MaxValue);
    Console.WriteLine(decimal.MinValue);

    int ia = 10;
    int ib = 12;
    double da = 0.05;
    double db = -0.22;
    decimal dea = 1500.33m;
    decimal deb = -500.022m;

    Console.WriteLine(ia.CompareTo(ib)); // < 0
    Console.WriteLine(da.CompareTo(db)); // > 0
    Console.WriteLine(dea.CompareTo(deb)); // > 0

}


static void PrintArray<T>(string msg, T[] array)
{
    Console.WriteLine($"{msg}{string.Join(", ", array)}");
}