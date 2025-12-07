using BarberShop_namespace;
using System;
using System.Threading;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        IBarberShop shop = new BarberShop(waitingSeats: 3);

        Thread barberThread = new Thread(shop.BarberWork);
        barberThread.Start();

        Random rnd = new Random();
        for (int i = 1; i <= 15; i++)
        {
            int id = i;
            Thread visitorThread = new Thread(() =>
            {
                Visitor v = new Visitor(id);
                v.Enter(shop);
            });

            visitorThread.Start();
            Thread.Sleep(rnd.Next(500, 1500));
        }

        Console.ReadLine();
    }
}
