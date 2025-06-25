using Project.DataAccess;
using Project.Entities;
using Project.Business;

namespace Project.ConsoleUI;

internal class Program
{
    static void Main(string[] args)
    {
        ProductManager productManager = new ProductManager(new EFProductDal());
        CustomerManager customerManager = new CustomerManager(new EFCustomerDal());
        EmployeeManager employeeManager = new EmployeeManager(new EFEmployeeDal());

        Console.WriteLine("1-Ürünleri Listele\n2-Müşterileri Listele\n3-Çalışanları Listele\n\nBir işlem seçiniz: ");
        int input = Convert.ToInt32(Console.ReadLine());


        if (input == 1)
        {
            foreach (var product in productManager.GetAll())
            {
                Console.WriteLine("****************************");
                Console.WriteLine(product.ProductName);
                Console.WriteLine("Fiyatı: " + product.UnitPrice);
                Console.WriteLine("Stok Adedi: " + product.UnitsInStock);
                Console.WriteLine("****************************");
            }
        }

        else if (input == 2)
        {
            foreach (var customer in customerManager.GetAll())
            {
                Console.WriteLine("****************************");
                Console.WriteLine(customer.ContactName);
                Console.WriteLine(customer.CompanyName);
                Console.WriteLine("****************************");
            }
        }
        else if (input == 3)
        {
            foreach (var employee in employeeManager.GetAll())
            {
                Console.WriteLine("****************************");
                Console.WriteLine(employee.FirstName + " " + employee.LastName);
                Console.WriteLine("****************************");
            }

        }
        else
        {
            Console.WriteLine("Geçersiz bir işlem seçtiniz.");
        }

        //Console.WriteLine("-----------------------------");

        //foreach (var customer in customerManager.GetAll())
        //{
        //    Console.WriteLine(customer.ContactName);
        //}

        //Console.WriteLine("-----------------------------");

        //foreach (var employee in employeeManager.GetAll())
        //{
        //    Console.WriteLine(employee.FirstName + " " + employee.LastName);
        //}

        //productManager.Add(new Product { ProductName = "Masa", CategoryId=1, QuantityPerUnit = "4 ayaklı masa", UnitPrice = 1000, UnitsInStock = 10 });

        //productManager.Add(new Product { ProductName = "Masa", CategoryId=1, QuantityPerUnit = "4 ayaklı masa", UnitPrice = 1000, UnitsInStock = 10 });

        //Console.WriteLine(productManager.GetById(1).ProductName);

        //foreach (var product in productManager.GetAll())
        //{
        //    Console.WriteLine(product.ProductName);
        //}

        //try
        //{
        //    productManager.Add(new Entities.Product { ProductId = 10, ProductName = "Masa", QuantityPerUnit = "4 ayaklı masa", UnitPrice = 1000, UnitsInStock = 10 });

        //}
        //catch (DuplicateProductException exception)
        //{
        //    Console.WriteLine(exception.Message);

        //}


        //PersonnelManager personnelManager = new PersonnelManager(new EFPersonnelDal());
        //foreach (var personnel in personnelManager.GetAll())
        //{
        //    Console.WriteLine("{0} / {1} / {2}", personnel.Id, personnel.Name, personnel.Surname);
        //}

    }
}
