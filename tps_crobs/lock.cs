using System;
using System.Threading;

int counter = 0;
object gate = new();

void Work()
{
    for (int i = 0; i < 1_000_000; i++){
		lock (gate) {
			counter++;
		}
	}
}

var t1 = new Thread(Work);
var t2 = new Thread(Work);


t1.Start(); t2.Start();
t1.Join();  t2.Join();

Console.WriteLine(counter); // often less than 2000000

