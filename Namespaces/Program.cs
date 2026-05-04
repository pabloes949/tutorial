/* USING
 *  odpowiednik import w Java
 *  pozwala pisać nazwy importowanych klas bez pełnej ścieżki
 *  dla klas w ramach jednej przestrzeni nazw nie jest wymagane podawanie pełnej ścieżki - a więc i using
 *  gdy odwołujemy się do klas z innej przestrzeni nazw (namespace)
 *    aby nie podawać pełnej ścieżki do innej przestrzeni nazw
 *    można wykorzystać using
 */

//using [namespace]
//dzięki using można używać klas z tych namespace bez pełnej ścieżki
using ShopSystem.Sales;
using ShopSystem.Warehouse;

/* file-scoped namespace
*  wszystko poniżej należy do namespace ShopSystem
*  nie można w 1 pliku mieszać block-scoped i file-scoped namespace
*  1 plik może mieć 1 file-scoped namespace
*  1 plik może mieć wiele block-scoped namespaces
*/

namespace ShopSystem;

class Program
{
    static void Main(string[] args)
    {
        //.NET dodaje implicit usings automatycznie
        //zadziała nawet bez using System;
        System.Console.WriteLine("==NAMESPACES");
        Console.WriteLine();

        /* klasa z tego samego namespace
         * Program i Customer są w namespace ShopSystem
         * więc nie trzeba pisać ShopSystem.Customer
         */
        ShopSystem.Customer customerA = new ShopSystem.Customer("Alicja"); //można odwołać się też pełną nazwą
        Customer customerB = new Customer("Julian");

        /* klasa z innego namespace dzięki using
         * Order jest w ShopSystem.Sales
         * ale na górze mamy using ShopSystem.Sales;
         */
        Order order = new Order(1001);
        order.Show();

        /* klasa z innego napespace przy użyciu pełnej ścieżki
         * można zawsze odwołać się pełną nazwą
         */
        //klasa z innego napespace przy użyciu pełnej ścieżki
        ShopSystem.Warehouse.Product product = new ShopSystem.Warehouse.Product("Laptop");
        product.Show();

        /* dwie klasy o tej samej nazwie w różnych namespace
         * w Sales i Warehouse mamy klasę Employee
         * więc trzeba doprecyzować o którą chodzi
         */
        
        Sales.Employee salesEmployee = new Sales.Employee("Anna", "Sales Specialist");
        salesEmployee.Show();

        Warehouse.Employee warehouseEmployee = new Warehouse.Employee("Marek", "Warehouse Operator");
        warehouseEmployee.Show();
    }
}

class Customer
{
    public string Name { get; set; }

    public Customer(string name)
    {
        Name = name;
    }

    public void Show()
    {
        Console.WriteLine($"Customer z namespace ShopSystem: {Name}");
    }
}