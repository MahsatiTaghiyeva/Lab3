using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{

    //Order adlı class yaradın.
    class Order
    {
        //Class daxilində aşağıdakı field-lar olmalıdır:
        public string Id = "";
        public string ProductName = "";
        public int Count;
        public double Price;
        //Order class-ında 2 constructor yaradın.
        //Məhsulun sayı göndərilərsə, Count həmin dəyərə bərabər olmalıdır.
        //Məhsulun sayı göndərilməzsə, Count avtomatik olaraq 1 olmalıdır.
        //Digər məlumatlar constructor vasitəsilə təyin edilməlidir.
        public Order(string id, string productName, int count, double price)
        {
            Id = id;
            ProductName = productName;
            Count = count;
            Price = price;
        }
        public Order(string id, string productName, double price)
        {
            Id = id;
            ProductName = productName;
            Count = 1;
            Price = price;

        }
        //Sifarişin ümumi məbləğini geri qaytaran metod yaradın.
        public double TotalPrice()
        {
            return Count * Price;
        }
        //Məhsulun sayını artıran metod yaradın.
        // n göndərilməzsə, Count 1 artır
        // n göndərilərsə, Count n qədər artır
        public void IncreaseCount(int n = 1)
        {
            Count += n;
        }
        public void DisplayOrderInfo()
        {
            Console.WriteLine($"Id: {Id}, Product Name: {ProductName}, Count: {Count}, Price: {Price}, Total Price: {TotalPrice()}");
        }
        public double ChangePrice(double newPrice)
        {
            double oldPrice = Price;
            Price = newPrice;
            double diff = Price - oldPrice;
            return diff;
        }
    }
}

