using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;


/*Un magazzino contiene inizialmente 30 prodotti. L'accesso al magazzino avviene attraverso cinque operatori:
Tre addetti alle vendite, che prelevano prodotti dal magazzino.
Due addetti al rifornimento, che aggiungono prodotti al magazzino.
Ogni operatore è rappresentato da un thread indipendente.
Il magazzino ha una capacità massima di 50 prodotti.

Ogni addetto alle vendite deve effettuare 10 tentativi di vendita. Per ogni tentativo deve:
Attendere un intervallo casuale compreso tra 100 e 500 millisecondi.
Generare una richiesta casuale compresa tra 1 e 5 prodotti.
Verificare che siano disponibili abbastanza prodotti.
Se la disponibilità è sufficiente, prelevare i prodotti e aggiornare il numero totale di prodotti venduti.
Altrimenti, comunicare che la vendita non può essere effettuata.
Ogni addetto al rifornimento deve effettuare 10 tentativi di rifornimento. Per ogni tentativo deve:
Attendere un intervallo casuale compreso tra 100 e 500 millisecondi.
Generare una quantità casuale compresa tra 1 e 10 prodotti.
Verificare che nel magazzino ci sia spazio sufficiente.
Se lo spazio è sufficiente, aggiungere i prodotti e aggiornare il numero totale di prodotti riforniti.
Altrimenti, comunicare che il rifornimento non può essere effettuato.
Il programma deve utilizzare la classe Mutex per garantire la mutua esclusione.

Il programma principale deve attendere la terminazione di tutti e cinque i thread e stampare:
Numero iniziale di prodotti.
Numero totale di prodotti venduti.
Numero totale di prodotti riforniti.
Numero finale di prodotti disponibili.*/
Random rnd = new Random();
int Venduti = 0;
int riforniti = 0;

Mutex mutex = new Mutex();
List<string> Magazzino = Enumerable.Repeat("prodotto", 30).ToList();

void rifornimento()
{
    for (int i = 0; i < 10; i++)
    {

        Thread.Sleep(rnd.Next(100, 501));
        int prodotti = rnd.Next(1, 11);
        mutex.WaitOne();
        if (Magazzino.Count + prodotti <= 50)
        {
            riforniti+=prodotti;
            Magazzino.AddRange(Enumerable.Repeat("prodotto", prodotti));
        }
        else
        {
            Console.WriteLine("Magazzino Pieno");
        }
        mutex.ReleaseMutex();
    }


}

void vendita()
{
    for (int i = 0; i < 10; i++)
    {
        int Many = rnd.Next(1, 6);
        Thread.Sleep(rnd.Next(100, 501));
        mutex.WaitOne();
        if (Magazzino.Count >= Many)
        {
            Venduti += Many;
            Magazzino.RemoveRange(0, Many);
        }
        else
        {
            Console.WriteLine("NON CI SONO PRODOTTI");
        }
        mutex.ReleaseMutex();
    }
}

var Ved1 = new Thread(vendita);
var Ved2 = new Thread(vendita);
var Ved3 = new Thread(vendita);
var Rif1 = new Thread(rifornimento);
var Rif2 = new Thread(rifornimento);

Ved1.Start();
Ved2.Start();
Ved3.Start();
Rif1.Start();
Rif2.Start();

Ved1.Join();
Ved2.Join();
Ved3.Join();
Rif1.Join();
Rif2.Join();

Console.WriteLine("prodotti iniziali = 30");
Console.WriteLine($"prodotti venduti = {Venduti}");
Console.WriteLine($"prodotti riforniti = {riforniti}");
Console.WriteLine($"prodotti disponibili = {Magazzino.Count}");
