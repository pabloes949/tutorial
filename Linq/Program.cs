using Linq;

/*
   Linq - language integrated query
   Wprowadzenie języka zapytań do języka obiektowego
   Linq to metody rozszerzające (extension methods) z namespace System.Linq
   Metody służą do pracy z
    * kolekcjami (klasy implementujące IEnumerable<T>
    * JSON, plikami, bazami danych

   Metody są zaimplementowane jako metody statyczne w klasie Enumerable
   Metody: Where, Select, OrderBy, GroupBy, First, Count, Any, itd.
   Klasa Enumerable znajduje się w System.Linq

   Większość kolekcji impolementuje IEnumerable: List, Array, Dictionary, HashSet, Queue, Stack
   Metody Linq również zwracają obiekt IEnumerable - co pozwala na łączenie metod w łańcuchy wywołań

   Dwie dostępne składnie:
   1. Query syntax - podobny do SQL
   2. Lambda syntax

   Każda metoda Linq zwraca obiekt IEnumerable, co znaczy, że można łączyć metody w łańcuchu wywołań
 */


var students = new List<Student>
{
    new Student("Julia", "Nowak", DateTime.Parse("1999-03-10"), "s40392", 1, [4, 3.5, 5, 4, 4.5]),
    new Student("Kacper", "Kowalski", DateTime.Parse("2001-07-21"), "s91825", 3, new double[] { 3, 3.5, 4 }),
    new Student("Anna", "Wiśniewska", DateTime.Parse("2000-01-14"), "s15739", 4, new double[] { 4.5, 5, 4, 4.5 }),
    new Student("Michał", "Wójcik", DateTime.Parse("1998-11-02"), "s73492", 5, new double[] { 3, 3, 3.5, 4 }),
    new Student("Oliwia", "Kamińska", DateTime.Parse("2002-05-19"), "s62514", 3, new double[] { 5, 4.5, 4 }),
    new Student("Jakub", "Lewandowski", DateTime.Parse("1999-09-30"), "s39284", 4, new double[] { 3.5, 4, 4.5, 5 }),
    new Student("Natalia", "Zielińska", DateTime.Parse("2001-12-12"), "s50891", 4, new double[] { 4, 4, 4.5 }),
    new Student("Piotr", "Szymański", DateTime.Parse("2000-04-05"), "s74612", 2, new double[] { 3, 2.5, 3.5 }),
    new Student("Zuzanna", "Woźniak", DateTime.Parse("2002-08-23"), "s81932", 1, new double[] { 4.5, 5, 4.5 }),
    new Student("Mateusz", "Dąbrowski", DateTime.Parse("1997-02-18"), "s28471", 1, new double[] { 3, 3.5, 4, 4.5 }),
    new Student("Wiktoria", "Kozłowska", DateTime.Parse("2001-06-11"), "s93641", 1, new double[] { 4, 5 }),
    new Student("Bartosz", "Jankowski", DateTime.Parse("1999-10-09"), "s47293", 2, new double[] { 3.5, 4, 4 }),
    new Student("Aleksandra", "Mazur", DateTime.Parse("2000-03-27"), "s61592", 3, new double[] { 5, 4.5, 4 }),
    new Student("Tomasz", "Krawczyk", DateTime.Parse("1998-12-01"), "s12847", 5, new double[] { 3, 3.5 }),
    new Student("Karolina", "Piotrowska", DateTime.Parse("2002-09-14"), "s59203", 5, new double[] { 4, 4.5, 5 }),
    new Student("Dominik", "Grabowski", DateTime.Parse("2001-01-30"), "s84729", 4, new double[] { 3, 3.5, 4, 4 }),
    new Student("Magdalena", "Pawłowska", DateTime.Parse("1999-05-22"), "s37518", 3, new double[] { 4.5, 5 }),
    new Student("Łukasz", "Michalski", DateTime.Parse("2000-07-03"), "s96420", 1, new double[] { 3, 4, 4.5 }),
    new Student("Patrycja", "Król", DateTime.Parse("2002-02-25"), "s21984", 2, new double[] { 4, 4.5, 5, 5 }),
    new Student("Sebastian", "Wieczorek", DateTime.Parse("1998-08-17"), "s70395", 3, new double[] { 2.5, 3, 3.5, 4 })
};

var fields = new List<Field>
{
    new Field("IT", 1),
    new Field("Math", 2),
    new Field("Physics", 3),
    new Field("Economics", 4),
    new Field("Biology", 5)
};


/* EXTENSION METHODS

   Są to metody rozszerzające (extension methods) - mimo że są to statyczne metody klasy Enumerable,
   to rozszerzają one interfejs IEnumerable<T>, dzięki temu zapis:
   numbers.Where(x => x > 5); - kompilator zmienia w - Enumerable.Where(numbers, x => x > 5);

 */

//class MyExtensions definiuje statyczną metodę Hello którą rozszerza na IEnumerable<>
List<int> numbers1 = new List<int>() { 1, 2, 3, 4, 5 };
numbers1.Hello(); //wywołanie extension method 


/* DEFERRED EXECUTION

  Metody nie wykonują się w chwili ich wywołania
  Pod spodem buduje się pipeline operacji, które wykonają się dopiero podczas odwołania się do wyniku
  Metody Linq nie wykonują się osobno - każdy element sekwencyjnie przechodzi przez pipieline metod aż do wyniku
  przerwanie pileline następuje poprzez wywołanie: .ToList(), .ToArray(), .Count(), .First(), .Any()

 */
Console.WriteLine("\n\nDEFERRED EXECUTION =======================================");

List<int> numbers2 = new List<int>() { 1, 2, 3, 4, 5 };
IEnumerable<int> result1 = numbers2
    .Where(x =>
    {
        Console.WriteLine($"Where: {x}");
        return x > 2;
    })
    //.ToList()  //buduje całą listę zamiast puszczania sekwencyjnie elementów przez pipeline metod
    .Select(x =>
    {
        Console.WriteLine($"Select: {x}");
        return x * 10;
    });


Console.WriteLine("After Where() and Select() call");
foreach (var x in result1) Console.WriteLine($"Result: {x}");


/* SELECT
   Przekształca elementy kolekcji w coś innego
   Odpowiednik map() w innych językach
   Func<T, bool> predicate - predykat w metodzie Where()

 */
Console.WriteLine("\n\nSELECT =======================================");

var numbers3 = new List<int> { 1, 2, 3, 4, 5 };
var result2 = numbers3.Select(x => x * 10); //zmapowane wartości
Console.WriteLine(String.Join(", ", result2));

var result2a =
    from x in numbers3 //wskazujemy element z kolekcji
    select x * 10; //wskazujemy co zrobić z tym elementem
// Console.WriteLine(String.Join(", ", result_b));

var result3 = numbers3.Select(x => $"Value: {x}"); //zmapowany typ
Console.WriteLine(String.Join(", ", result3));

var result3a =
    from x in numbers3
    select $"Value: {x}";
// Console.WriteLine(String.Join(", ", result_c));

var result4 = students.Select(s => s.Name); //pole String z klasy
Console.WriteLine(String.Join(", ", result4));
var result4a =
    from s in students
    select s.Name;
// Console.WriteLine(String.Join(", ", result_d));

//mapowanie instancji klasy Student na obiekty anonimowe
var result5 = students.Select(s => new { Name = s.Name, IsAdult = s.BirthDate <= DateTime.Today.AddYears(-18) });
Console.WriteLine(String.Join(", ", result5));
var result5a =
    from s in students
    select new { Name = s.Name, YearOfBirth = s.BirthDate.Year };
Console.WriteLine(String.Join(", ", result5a));


/* WHERE
   Filtruje elementy - wybiera tylko te elementy które spełniają warunek
   jako parametr przyjmuje Func - in:element kolekcji; out: boolean (wynik warunku)

   implementacja extension method .Where():
   public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)

 */

var numbers4 = new List<int> { 1, 5, 756, 23, 65, 2, 64686, 34, 456, 7, 65, 234, 4, 56875, 4, 3, 234, 2, 765 };
var result6 = numbers4.Where(x => x % 2 == 0); //parzyste
Console.WriteLine(String.Join(", ", result6));
var result6a =
    from x in numbers4
    where x % 2 == 1 //nieparzyste
    select x; //select wymagane w notacji SQL
Console.WriteLine(String.Join(", ", result6a));

//lambdę można zadeklarować osobno
var fun1 = (int elem) => elem % 3 == 0;
var result6b = numbers4.Where(fun1);
Console.WriteLine(String.Join(", ", result6b));

var result7 = students.Where(s => s.Name.StartsWith("M"));
Console.WriteLine(String.Join(", ", result7));
var result7a =
    from s in students
    where s.Name.StartsWith("W")
    select s.Name; //Where().Select() - co zwracamy po filtrowaniu
Console.WriteLine(String.Join(", ", result7a));


/* ORDERBY, ORDERBYDESCENDING, THENBY, THENBYDESCENDING
   ORDER, ORDERDESCENDING
    OrderBy → sortowanie rosnąco
    OrderByDescending → sortowanie malejąco
    ThenBy → drugie kryterium sortowania
    ThenByDescending → drugie kryterium malejąco

 */

Console.WriteLine("\n\nSort by year of birth (asc):");
var result8 = students
    .OrderBy(s => s.BirthDate.Year)
    .Select(s => $"{s.BirthDate} {s.Name} {s.Surname} ");
foreach (var s in result8) Console.WriteLine($"{s}");

var result8a =
    from s in students
    orderby s.BirthDate.Year
    select $"{s.BirthDate} {s.Name} {s.Surname} ";

Console.WriteLine("\n\nSort by year of birth (asc), then by surname (asc):");
var result9 = students
    .OrderBy(s => s.BirthDate.Year)
    .ThenBy(s => s.Surname) //tylko po .OrderBy() | .OrderByDescending()
    .Select(s => $"{s.BirthDate} {s.Name} {s.Surname} ");
foreach (var s in result9) Console.WriteLine($"{s}");

var result9a =
    from s in students
    orderby s.BirthDate.Year, s.Surname //sotrowanie po przecinku
    select $"{s.BirthDate} {s.Name} {s.Surname} ";

Console.WriteLine("\n\nSort by year of birth (desc), then by name (desc):");
var result10 = students
    .OrderByDescending(s => s.BirthDate.Year)
    .ThenByDescending(s => s.Surname) //tylko po .OrderBy() | .OrderByDescending()
    .Select(s => $"{s.BirthDate} {s.Name} {s.Surname} ");
foreach (var s in result10) Console.WriteLine($"{s}");

var result10a =
    from s in students
    orderby s.BirthDate.Year descending, s.Surname descending //słowo kluczowe descending
    select $"{s.BirthDate} {s.Name} {s.Surname} ";

Console.WriteLine("\n\nSort by year of birth (asc), then by number of grades (asc), then by name (desc): ");
var result11 = students
    .OrderBy(s => s.BirthDate.Year)
    .ThenBy(s => s.Grades.Length)
    .ThenByDescending(s => s.Name)
    .Select(s => $"{s.BirthDate} {s.Name} {s.Grades.Length} ");
foreach (var s in result11) Console.WriteLine($"{s}");

var numbers4a = new List<int> { 11, 5, 7, 3, 44, 1, 8, 6 };
var result11a = numbers4a.Order();
var result11b = from x in numbers4a orderby x ascending select x;
var result11c = numbers4a.OrderDescending();
var result11d = from x in numbers4a orderby x descending select x;
Console.WriteLine(String.Join(", ", result11a)); //sortowanie ASC bez parametru
Console.WriteLine(String.Join(", ", result11c)); //sortowanie DESC bez parametru

//var result11e = students.Order();  //Exception - at least one element must implement IComparable
//Console.WriteLine(String.Join(", ", result11e));

/* FIRST, FIRSTORDEFAULT
    First() zwraca pierwszy element kolekcji
 */

var numbers5 = new List<int> { 5, 2, 8, 1 };

var result12 = numbers5.First();
Console.WriteLine(result12);

var result13 = numbers5.First(x => x % 2 == 0); //pierwsza parzysta
Console.WriteLine(result13);

try
{
    // gdy brak takiego elementu w kolekcji (lub gdy kolekcja pusta) .First() wyrzuca wyjątek
    var result14 = numbers5.First(x => x < 0); //pierwsza mniejsza od 0 - nie istnieje
    Console.WriteLine(result14);
}
catch (InvalidOperationException e)
{
    Console.Error.WriteLine(e.Message);
}

var result15 = numbers5.FirstOrDefault(x => x < 0); //pierwsza mniejsza od 0 - nie istnieje
Console.WriteLine(result15); //zwracana wartość domyślna; dla int = 0

var result15a = (
    from x in numbers5
    where x < 0
    select x).FirstOrDefault(); //brak first / firstordefault w notacji SQL
Console.WriteLine(result15a);

var result16 = students.First(s => s.Grades.Length > 2);
Console.WriteLine(result16);

Student? result17 = students.FirstOrDefault(s => s.BirthDate.Year < 1990);
Console.WriteLine($"Born before 1990: {result17?.ToString() ?? "not-found"}");

var names1 = new List<string> { };
var result17a = names1.FirstOrDefault("Could not found any number"); //source or default value if the sequence is empty

var ints1 = new List<int>() { 4, 4, 1, 3, 7 };
var negative1 = ints1.FirstOrDefault(v => v < 0, -1);

/* ANY, ALL
    .Any() zwraca true gdy tylko znajdzie pierwszy element spełniający warunek predykatu
    .Any() zwraca false gdy przeiteruje po wszystkich elementach i żaden nie spełnia warunku
    .All() zwraca false gdy tylko znajdzie pierwszy element niespełniający warunku predykatu
    .All() zwraca true gdy przeiteruje po wszystkich elementach i wszystkie spełniają warunek
 */

var numbers6 = new List<int> { };
var numbers7 = new List<int> { 5, 2, 8, 1 };

var result18 = numbers6.Any(); //false .Any() bez parametru sprawdza czy kolekcja jest pusta
Console.WriteLine(result18);
var result19 = numbers7.Any(); //true
Console.WriteLine(result19);
var result20 = numbers7.Any(x => x % 2 == 0);
Console.WriteLine(result20);

var result23 = numbers6.All(x => x % 2 == 0); // .All() wymaga 1 parametru (predykat)
Console.WriteLine($"All on empty list: {result23}"); //true

var result24 = students.Any(s => s.Name.StartsWith('A') || s.Name.EndsWith('z'));
Console.WriteLine(result24); //true

var result25 = students.All(s => s.Grades.Any()); //czy wszyscy studenci mają co najmniej 1 ocenę
Console.WriteLine(result25);


/* COUNT
    .Count() zlicza elementy kolekcji - zwraca int z liczbą elementów spełniających predykat
    .Count() przechodzi całą kolekcję aby policzyć wszystkie wystąpienia
    Tam gdzie to możliwe należu używać .Any() zamiast np. .Count() > 0
 */

var numbers8 = new List<int> { 5, 2, 8, 1 };
var result26 = numbers8.Count(); //4
Console.WriteLine(result26);

var numbers8a = new List<int> { 5, 2, 8, 1 };
var result26a = numbers8.Count(x => x % 2 == 0); //.Count(predykat) - zlicza wystąpienia które spełniają warunek
Console.WriteLine($"Count: {result26a}"); //2


var result27 = students.Count(s => s.BirthDate.Year > 2000);
Console.WriteLine(result27); //8
var result27a = (
    from s in students
    where s.BirthDate.Year < 2000
    select s).Count(); //brak notacji SQL dla .Count()

/* DISTINCT
    .Distinct() usuwa duplikaty z kolekcji

 */

//działa dobrze dla prostych typów: int, string, DateTime, double
var numbers9 = new List<int> { 1, 2, 2, 3, 3, 3, 4 };
var result28 = numbers9.Distinct();
Console.WriteLine(String.Join(", ", result28));

var result28a = (
    from x in numbers9
    select x
).Distinct(); //brak notacji SQL dla .Distinct()

var result29 = students
    .Select(s => s.BirthDate.Year)
    .Distinct()
    .Order();
Console.WriteLine(String.Join(", ", result29));

var studentsB = new List<Student>
{
    new Student("Karolina", "Michalska", DateTime.Parse("2000-03-02"), "s12300", 1, []),
    new Student("Karolina", "Michalska", DateTime.Parse("2000-03-02"), "s12300", 2, [])
};


//każda instancja ma inną referencję - nawet jeśli dane takie same
var result30 = studentsB.Distinct();
Console.WriteLine(String.Join(", ", result30));

//Distinct() działa na obiektach anonimowych
//obiekt anonimowy implementuje Equals()
//.Distinct() porównuje obiekty za pomocą Equals()
//pomimo że obiekty anonimowe są typu referencyjnego
//porównanie dwóch obiektów anonimowych które mają te same pola o tych samych wartościach zwróci TRUE
var result31 = studentsB
    .Select(s => new { Name = s.Name, Surname = s.Surname, Index = s.Index })
    .Distinct();
Console.WriteLine($"Distinct na typie anonimowym: {String.Join(", ", result31)}");

var a = new { Name = "Julia" };
var b = new { Name = "Julia" };
Console.WriteLine(a.Equals(b)); //true
Console.WriteLine(a == b); // false


/* SKIP, TAKE
    .Skip(int n) - pomiń pierwsze n elementów
    .Take(int n) - weź pierwsze n elementów
 */

var numbers10 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
var result32 = numbers10.Take(3); //weź pierwsze 3
Console.WriteLine(String.Join(", ", result32));

var result33 = numbers10.Skip(3); //pomiń pierwsze 3 i zwróć pozostałe
Console.WriteLine(String.Join(", ", result33));

var result34 = numbers10.Skip(5).Take(5); //pomiń pierwsze 5 i zwróć kolejne 5
Console.WriteLine(String.Join(", ", result34));

var result35 = numbers10.Take(10).Skip(8); //8,9
Console.WriteLine(String.Join(", ", result35));

var result36 = numbers10.Skip(8).Take(2); //8,9
Console.WriteLine(String.Join(", ", result36));

var result37 = numbers10.Skip(numbers10.Count() - 1); //weź ostatni
Console.WriteLine(String.Join(", ", result37));


/* JOIN
    .Join()
    łączy dwie kolekcje na podstawie wskazanych kluczy z każdej kolekcji
    Łączone są te instancje których wartości kluczy do siebie pasują
 */

var result38 = students.Join(
    fields, //druga kolekcja łączona
    s => s.Field, //wskazujemy klucz z kolekcji 1
    f => f.Id, //wskazujemy klucz z kolekcji 2
    (s, f) => new { Name = s.Name, Surname = s.Surname, Index = s.Index, Field = f.Name } //wynik
);

Console.WriteLine(String.Join(", ", result38));

var result38a =
    from s in students //instancja kolekcji source
    join f in fields //instancja kolekcji target
        on s.Field equals f.Id //wskazanie kluczy do porównania
    select new { Name = s.Name, Surname = s.Surname, Field = f.Name }; //postać wynikowa

Console.WriteLine(String.Join(", ", result38a));


var studentsC = new List<Student>
{
    new Student("Alicja", "Lach", DateTime.Parse("2000-07-03"), "s96420", 1, new double[] { 3, 4, 4.5 }),
    new Student("Julia", "Jońska", DateTime.Parse("2002-02-25"), "s21984", 2, new double[] { 4, 4.5, 5, 5 }),
    new Student("Weronika", "Wilk", DateTime.Parse("1998-08-17"), "s70395", 10, new double[] { 2.5, 3, 3.5, 4 })
};

var fieldsC = new List<Field>
{
    new Field("IT", 1),
    new Field("Math", 1)
};

//jeśli dany Field ma zduplikowany ID - .Join() zwróci element połączenia dla każdego pasującego elementu
//jeśli brak danego ID w drugiej kolekcji - nowa kolekcja nie posiada połączenia
var result39 = studentsC.Join(
    fieldsC, //druga kolekcja łączona z duplikatami ID
    s => s.Field, //wskazujemy klucz z kolekcji 1 (ID:1)
    f => f.Id, //wskazujemy klucz z kolekcji 2 (pasuje IT:1 oraz Math:1)
    (s, f) => new { Name = s.Name, Surname = s.Surname, Index = s.Index, Field = f.Name } //wynik
);
//1 student przypisany do 2 kierunków
//student z Field:10 - brak w kolekcji wynikowej bo brak kierunku o id:10
foreach (var student in result39) Console.WriteLine(student);


/* GROUPBY
    .GroupBy() - grupuje elementy według klucza i zwraca kolekcję grup
    Każda grupa ma swój ID - elementy są grupowane wg ID
 */

var numbers11 = new[] { 1, 2, 3, 4, 5, 6 };

//indywidualne klucze: [0, 1] - ponieważ predykat GroupBy zwraca albo 0 albo 1 - czyli reszta z dzielenia
var result40 = numbers11.GroupBy(x => x % 2);
foreach (var group in result40) Console.WriteLine(group.Key); //wartość klucza



foreach (var group in result40)
foreach (var elem in group)
    Console.WriteLine($"Group {group.Key}: {elem}");

var result40a =
    from x in numbers11
    group x by x % 2
    into gr
    select new { Key = gr.Key, Vals = gr };

foreach (var nums in result40a)
foreach (var val in nums.Vals)
    Console.WriteLine($"Group {nums.Key}: {val}");

var result41 = students.GroupBy(s => s.BirthDate.Year);
foreach (var g in result41)
{
    Console.WriteLine($"Group: {g.Key}; students: {g.Count()}");
    foreach (var el in g)
        Console.WriteLine($"Group: {g.Key}; student: {el.ToString()}");
}


/* SELECTMANY
    .SelectMany()
    spłaszcza kolekcję kolekcji, np. List<List<int>> >> List<int>
 */

var numbers12 = new List<List<int>>
{
    new List<int> { 1, 2, 3 },
    new List<int> { 4, 5 },
    new List<int> { 6 }
};

//zwykły Select() zwóriłby kolekcję kolekcji [[1,2,3], [4,5], [6]]
var result42 = numbers12.SelectMany(x => x);
Console.WriteLine(String.Join(", ", result42));

var result42a =
    from subList in numbers12
    from num in subList
    select num;

Console.WriteLine(String.Join(", ", result42a));

//wypisz wszystkie oceny wszystkich studentów
var result43 = students.SelectMany(s => s.Grades);
Console.WriteLine(String.Join(", ", result43));

var result43a =
    from student in students
    from grade in student.Grades //iterujemy po subliście
    select grade;
Console.WriteLine(String.Join(", ", result43a));

//drugi parametr
var result44 = students.SelectMany(
    s => s.Grades, //iteruje po studentach a wskazujemy subkolekcję
    (s, grade) => new
        { Name = s.Name, Grade = grade } //iteruje po subkolekcji a wskazujemy w jakiej postaci ma zwrócić kolekcję
);
Console.WriteLine(String.Join(", ", result44));


/* MIN, MAX, AVERAGE, SUM
    agregacje - zwracają jeden wynik z wielu elementów kolekcji
 */

var numbers13 = new[] { 1, 2, 3, 4, 5 };
var result45 = numbers13.Average();
Console.WriteLine($"Average: {result45}");

var result46 = numbers13.Min();
Console.WriteLine($"Min: {result46}");

var result47 = numbers13.Max();
Console.WriteLine($"Max: {result47}");

var result48 = numbers13.Sum();
Console.WriteLine($"Sum: {result48}");

var result49 = students.Average(s => s.BirthDate.Year);
Console.WriteLine($"Average birth year: {result49}");

var result46A = students.Min(s => s.BirthDate.Year); //zwróci int
var result47A = students.Max(s => s.BirthDate.Year);
Console.WriteLine($"Min: {result46A}"); 
Console.WriteLine($"Max: {result47A}");

//średnia ocen studentów
var result50 = students
    .SelectMany(s => s.Grades)
    .Average();
Console.WriteLine($"Average grades: {result50}");

var result51 = students.Select(s => new { Name = s.Name, Surname = s.Surname, Average = s.Grades.Average() });
Console.WriteLine(String.Join(", ", result51));

//najmłodszy student - bez .Min(), .Max()
var result52 = students
    .OrderBy(s => s.BirthDate)
    .FirstOrDefault();
Console.WriteLine("Youngest: " + String.Join(", ", result52));

var result53 = students.MinBy(s => s.BirthDate);
Console.WriteLine($"Youngest: {result53}");

var result54 = students.MaxBy(s => s.BirthDate);
Console.WriteLine($"Youngest: {result54}");