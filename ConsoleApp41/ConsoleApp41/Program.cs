using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp41
{
    /*public class Program
    {
        static void Main(string[] args)
        {
            List<IPayment> payments = new List<IPayment>();

            payments.Add(new CardPayment());
            payments.Add(new CashPayment());

            foreach (var payment in payments)
            {
                payment.Pay(50);
                payment.GetPaymentInfo();
                Console.WriteLine("----------------------");
            }
        }


    }
    public interface IPayment
    {
        public void GetPaymentInfo();
        public void Pay(double amount);
    }

    public class CardPayment : IPayment
    {
        public void GetPaymentInfo()
        {
            Console.WriteLine("Nagd odenis icra olundu!");
        }
        public void Pay(double amount)
        {
            Console.WriteLine($"{amount} AZN odendi.");
        }
    }
    public class CashPayment : IPayment
    {
        public void GetPaymentInfo()
        {
            Console.WriteLine("Kartla odenis icra olundu!");
        }
        public void Pay(double amount)
        {
            Console.WriteLine($"{amount} AZN odendi.");
        }
    }*/

    /*public class Program
    {
        static void Main(string[] args)
        {
            IRepository<Student> studentRepo = new InMemoryRepository<Student>();

            studentRepo.Add(new Student { Id = 1, Name = "Hitler" });
            studentRepo.Add(new Student { Id = 2, Name = "Ataturk" });
            studentRepo.Add(new Student { Id = 3, Name = "Ceka" });

            var studentToRemove = new Student { Id = 3, Name = "Ceka" };
            studentRepo.Remove(studentToRemove);

            var students = studentRepo.GetAll();

            Console.WriteLine("Qalan Student'ler: ");
            foreach (var s in students) 
            {
                Console.WriteLine($"Id: {s.Id} | Name: {s.Name}");
            }
        }
    }
    public interface IRepository<T> 
    {
        public void Add(T item);
        public void Remove(T item);
        public List<T> GetAll();
    }
    public class InMemoryRepository<T> : IRepository<T> 
    {
        private List<T> _items = new List<T>();

        public void Add(T item) 
        {
            _items.Add(item);
        }
        public void Remove(T item) 
        {
            _items.Remove(item);
        }
        public List<T> GetAll() 
        {
            return _items;
        }
    }
    public class Student 
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Student other)
                return this.Id == other.Id;
            return false;
        }
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }*/

    /*public class Program
    {
        public static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
            new Product { Name = "Apple", Price = 100, InStock = true },
            new Product { Name = "Banana", Price = 30, InStock = true },
            new Product { Name = "Orange", Price = 60, InStock = false },
            new Product { Name = "Mango", Price = 80, InStock = true }
            };

            ProductFilter expensiveFilter = p => p.Price > 50;
            var expensiveProducts = ProductUtils.FilterProducts(products, expensiveFilter);

            ProductFilter inStockFilter = p => p.InStock;
            var availableProducts = ProductUtils.FilterProducts(products, inStockFilter);

            ProductFilter appleFilter = p => p.Name == "Apple";
            var appleProducts = ProductUtils.FilterProducts(products, appleFilter);

            Console.WriteLine("Qiymeti 50-den böyük mehsullar:");
            expensiveProducts.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("\nStokda olan mehsullar:");
            availableProducts.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("\nAdı Apple olan mehsullar:");
            appleProducts.ForEach(p => Console.WriteLine(p.Name));
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public bool InStock { get; set; }
    }

    public delegate bool ProductFilter(Product product);
    public class ProductUtils
    {
        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> result = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }*/
}
