namespace lab_4_part_3
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    class Program
    {
        // Черга для філософів (хто перший прийшов, той перший їсть)
        static Queue<int> queue = new Queue<int>();
        static object tableLock = new object();

        static void Main()
        {
            int n = 5;
            object[] forks = new object[n];
            for (int i = 0; i < n; i++) forks[i] = new object();

            for (int i = 0; i < n; i++)
            {
                int id = i;
                new Thread(() => {
                    while (true)
                    {
                        Console.WriteLine($"Філософ {id} роздумує...");
                        Thread.Sleep(new Random().Next(500, 1000));

                        lock (tableLock)
                        {
                            queue.Enqueue(id);
                            Console.WriteLine($"[ЧЕРГА] Філософ {id} став у чергу. Позиція: {queue.Count}");

                            // Чекаємо, поки прийде наша черга бути на початку
                            while (queue.Peek() != id)
                            {
                                Monitor.Wait(tableLock);
                            }
                        }

                        // Тепер ми перші в черзі - беремо виделки
                        lock (forks[id])
                        {
                            lock (forks[(id + 1) % n])
                            {
                                Console.WriteLine($"*** ФІЛОСОФ {id} ЇСТЬ (нарешті дочекався) ***");
                                Thread.Sleep(1000);
                            }
                        }

                        lock (tableLock)
                        {
                            queue.Dequeue(); // Виходимо з черги
                            Console.WriteLine($"Філософ {id} поїв і звільнив місце.");
                            Monitor.PulseAll(tableLock); // Кажемо іншим перевірити чергу
                        }
                    }
                }).Start();
            }
        }
    }
}
