using System;
/* block-scoped namespace:
 * tylko to, co jest w klamrach, należy do tego namespace
 * nie można w 1 pliku mieszać block-scoped i file-scoped namespace
 * 1 plik może mieć 1 file-scoped namespace
 * 1 plik może mieć wiele block-scoped namespaces
 */

namespace ShopSystem.Sales
{
    class Order
    {
        public int Number { get; set; }

        public Order(int number)
        {
            Number = number;
        }

        public void Show()
        {
            Console.WriteLine($"Order z namespace ShopSystem.Sales: nr {Number}");
        }
    }

    // Klasa o nazwie Employee
    // Tę samą nazwę wykorzystamy też w  namespace ShopSystem.Warehouse poniżej
    class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }

        public Employee(string name, string position)
        {
            Name = name;
            Position = position;
        }

        public void Show()
        {
            Console.WriteLine($"Employee z Sales: {Name}, stanowisko: {Position}");
        }
    }

    class SalesTester
    {
        public static void Run()
        {
            Console.WriteLine("--- Test z SalesModels.cs ---");
            /* klasa z tego samego namespace
             * jesteśmy w ShopSystem.Sales, więc używamy krótkiej nazwy
             */
            Order order = new Order(2002);
            order.Show();

            /* Klasa z innego namespace - wymagana pełna ścieżka bo nie używamy using Shopsystem
             * Customer jest w ShopSystem
             * kropka w namespace ShopSystem.Sales to tylko konwencja nazewnicza
             * nie tworzy relacji typu rodzic-dziecko
             * ShopSystem oraz ShopSystem.Sales to dwa niezależne namespaces
             */
            ShopSystem.Customer customer = new ShopSystem.Customer("Klient z Sales");
            customer.Show();

            /* Klasa z innego namespace - pełna ścieżka
             * Employee istnieje też w ShopSystem.Warehouse
             */
            ShopSystem.Warehouse.Employee warehouseEmployee = new ShopSystem.Warehouse.Employee("Alicja", "Kasjer");
            warehouseEmployee.Show();
        }
    }
}


// block-scoped namespace:
// tylko to, co jest w klamrach, należy do tego namespace
namespace ShopSystem.Warehouse
{
    class Product
    {
        public string Name { get; set; }

        public Product(string name)
        {
            Name = name;
        }

        public void Show()
        {
            Console.WriteLine($"Product z namespace ShopSystem.Warehouse: {Name}");
        }
    }

    // Taka sama nazwa klasy jak w ShopSystem.Sales
    // To działa, bo namespace jest inny
    class Employee
    {
        public string Name { get; set; }
        public string Role { get; set; }

        public Employee(string name, string role)
        {
            Name = name;
            Role = role;
        }

        public void Show()
        {
            Console.WriteLine($"Employee z Warehouse: {Name}, rola: {Role}");
        }
    }
}