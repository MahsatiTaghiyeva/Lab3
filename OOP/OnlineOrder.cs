using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    class OnlineOrder : Order
    {
        public double Distance;
        //Bütün lazımi məlumatlar constructor vasitəsilə təyin edilməlidir.
        public OnlineOrder(string id, string productName, int count, double price, double distance) : base(id, productName, count, price)
        {
            Distance = distance;
        }
        public double DeliveryPrice()
        {
            double DeliveryPrice = Distance / 5 * 2;
            Console.WriteLine($"Delivery Price: {DeliveryPrice}");
            return DeliveryPrice;
        }
        public void DisplayOnlineOrderInfo()
        {
            DisplayOrderInfo();
            DeliveryPrice();
            Console.WriteLine($"Məsafə: {Distance} Km");
            Console.WriteLine($"Çatdırılma: {DeliveryPrice()} AZN");
            Console.WriteLine($"Ümumi Məbləğ Çatdırılma ilə: {TotalPrice() + DeliveryPrice()} AZN");
        }
    }
}
