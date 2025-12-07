using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop_namespace
{
    public class BarberShop : IBarberShop
    {
        private readonly Queue<Visitor> waitingQueue = new Queue<Visitor>();
        private readonly int maxWaitingSeats;

        private readonly object lockObj = new object();
        private readonly AutoResetEvent barberWakeEvent = new AutoResetEvent(false);

        private bool barberSleeping = true;

        public BarberShop(int waitingSeats)
        {
            maxWaitingSeats = waitingSeats;
        }

        public void BarberWork()
        {
            while (true)
            {
                Visitor visitor = null;

                lock (lockObj)
                {
                    if (waitingQueue.Count == 0)
                    {
                        barberSleeping = true;
                        Console.WriteLine("Перукар заснув.");
                    }
                }

                barberWakeEvent.WaitOne();

                lock (lockObj)
                {
                    if (waitingQueue.Count > 0)
                    {
                        visitor = waitingQueue.Dequeue();
                    }
                }

                if (visitor != null)
                {
                    Console.WriteLine($"Перукар стриже відвідувача #{visitor.Id}...");
                    Thread.Sleep(2000);
                    Console.WriteLine($"Відвідувач #{visitor.Id} підстрижений!");
                }
            }
        }

        public void VisitorArrives(Visitor visitor)
        {
            lock (lockObj)
            {
                Console.WriteLine($"Відвідувач #{visitor.Id} зайшов у перукарню.");

                if (waitingQueue.Count < maxWaitingSeats)
                {
                    waitingQueue.Enqueue(visitor);
                    Console.WriteLine($"Відвідувач #{visitor.Id} сів у приймальні. Черга: {waitingQueue.Count}");

                    if (barberSleeping)
                    {
                        barberSleeping = false;
                        Console.WriteLine($"Відвідувач #{visitor.Id} розбудив перукаря!");
                    }

                    barberWakeEvent.Set();
                }
                else
                {
                    Console.WriteLine($"Немає місця! Відвідувач #{visitor.Id} пішов.");
                }
            }
        }
    }
}
