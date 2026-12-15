using System;
using System.Threading;

/*
    mutex è sostanzialmene una implementazione di un lock che ha come peculiarità il poter essere utilizzato su più processi

    la parte normale di lock è utilizzabile su simngolo processo
    senza lock si hanno race condition

    con i mutex abbiamo il muto esclusione ossia
    nel mutex si ha una istruzione specifica esplicitata da noi su quando rilasciarlo
    al contrario il lock viene rilasciato implicitamnte

    il pro di un mutex è che abbiamo libertà su quando rilasciare il mutex; può anche essere rilasciato in una funzione diversa

    la lock invece è interna al blocco di istruzioni e viene rilasciata quando termina quel blocco

    il contro è che il mutex essendo più complesso di un lock è più lento, richiede più risorse

*/

class Program
{
    static int counter = 0;
    static readonly Mutex mutex = new Mutex();

    static void Work()
    {
        for (int i = 0; i < 1000000; i++)
        {
            mutex.WaitOne();
            try { counter++; }
            finally { mutex.ReleaseMutex(); }
        }
    }

    static void Main()
    {
        Thread t1 = new Thread(Work);
        Thread t2 = new Thread(Work);
        t1.Start(); t2.Start();
        t1.Join();  t2.Join();

        Console.WriteLine(counter); // 2000000
        mutex.Dispose();
    }
}