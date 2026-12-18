using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

/*Realizzare un programma in C# che effettui la scomposizione in fattori primi di 20 numeri interi positivi (abbastanza alti).

Guardare i tempi:
- usando un singolo thread
- usando 2 thread
- aumentando il numero di thread fino a che il tempo non peggiora*/


List<uint> primi=new List<uint>();
List<uint> fattori=new List<uint>();
List<Thread> threads=new List<Thread>();
Mutex mutex = new Mutex();
List<uint> numeri=new List<uint>();



primi.Add(2);

uint n=3;
int ind=-1; 
void factor()
{
    mutex.WaitOne();
    ind++;
    long c = primi[ind];    
    mutex.ReleaseMutex();
    int fat = 0;
    do
    {
        if(fat < fattori.Count)
        {
            bool fattore = !(c%fattori[0]==0);
            if(fattore)
            {
                c /= fattori[0];
                fat = 0;
            }
            else
                fattori++;
        }
        else{
            numprimo();
        }
    }while (c == 0);

}

void numprimo()
{
    if(n==uint.MaxValue )
        return;
    for(int i=0; i<primi.Count;i++)
        if (n % primi[i] == 0)
        {
            n++;
            numprimo();
            return;
        }
    primi.Add(n);    
}

Console.WriteLine("scegliere il numero di Thread");
uint num_t=0;
gay:
try{
    num_t=uint.Parse(Console.ReadLine());
}
catch (Exception)
{
    Console.WriteLine("scegli un numero valido");
    goto gay;

}
if(num_t==0){
    Console.WriteLine("scegli un numero valido");
    goto gay;
}


for(int i=0; i<num_t; i++)
    threads.Add(new Thread());



Console.WriteLine("scegliere i numeri da scomporre in fattori primi");


for(int i=0; i<20; i++){
    lesbica:
    try{
        uint num_t=uint.Parse(Console.ReadLine());
        numeri.Add(num_t);
    }
    catch (Exception)
    {
        Console.WriteLine("scegli un numero valido");
        goto lesbica;

    }
}

for(int i=0; i<num_t; i++)
    threads[i].Start();

for(int i=0; i<num_t; i++)
    threads[i].Join();
