using System;
using System.Collections.Generic;


/*creare la classe LibrettoDiRisparmio che deve contenere:
    - obbligatoriamente un intestatario (condizione sulla set: num può essere nullo o spazio bianco)
    - numero di conto
    - saldo
    - lista delle operazioni effettuate

classe operazione:
    - tipo (preleva, versa)
    - importo

permettere all'utente di inserire operazioni e gestisce il saldo (utilizzare le proprietà).*/


class LibrettoDiRisparmio
{
    string intestatario, num_conto;
    int saldo;
    List<Operazione> operazioni;


    public string Intestatario{
        get
        {
            return intestatario;
        }

        set
        {
            if(value==null||value==" ")
                return;
            intestatario=value;
        }

    } 
    public int Num_conto{
        get
        {
            return num_conto;
        }

        set
        {
            if(value==null||value==" ")
                return;
            num_conto=value;
        }

    } 

    public int Saldo{
        get
        {
            return saldo;
        }


    }

    public LibrettoDiRisparmio()
    {
        operazioni = new List<Operazione>();
    }

    public void AggiungiOperazione(Operazione operazione)
    {
        operazioni.Add(operazione);
        if (operazione.Tipo == "versa")
        {
            saldo += operazione.Importo;
        }
        else if (operazione.Tipo == "preleva")
        {
            saldo -= operazione.Importo;
        }
    }



}

class Operazione
{
    string tipo;
    int importo;

    public string Tipo{
        get
        {
            return tipo;
        }

        set
        {
            if(value==null||value==" ")
                return;
            tipo=value;
        }

    } 
    public int Importo{
        get
        {
            return importo;
        }

        set
        {
            if(value==null||value==" ")
                return;
            importo=value;
        }

    } 
}

class Program
{
    static void Main(string[] args)
    {
        LibrettoDiRisparmio libretto = new LibrettoDiRisparmio();
        libretto.Intestatario = "Mario Rossi";
        libretto.Num_conto = "123456789";
        libretto.Saldo = 1000;

        iniz:
        Console.WriteLine("cosa vuoi fare?\n(1)versa\n(2)preleva\n(3)visualizza conto\n(4)uscita)");
        int scelta = int.Parse(Console.ReadLine());
        switch(scelta)
        {
            case 1:
                Console.WriteLine("inserisci importo da versare:");
                int importoVersamento = int.Parse(Console.ReadLine());
                Operazione operazioneVersamento = new Operazione();
                operazioneVersamento.Tipo = "versa";
                operazioneVersamento.Importo = importoVersamento;
                libretto.AggiungiOperazione(operazioneVersamento);
                break;
            case 2:
                Console.WriteLine("inserisci importo da prelevare:");
                int importoPrelievo = int.Parse(Console.ReadLine());
                Operazione operazionePrelievo = new Operazione();
                operazionePrelievo.Tipo = "preleva";
                operazionePrelievo.Importo = importoPrelievo;
                libretto.AggiungiOperazione(operazionePrelievo);
                break;
            case 3:
                Console.WriteLine("Intestatario: " + libretto.Intestatario);
                Console.WriteLine("Numero di conto: " + libretto.Num_conto);
                Console.WriteLine("Saldo: " + libretto.Saldo);
                break;
            case 4:
                Console.WriteLine("uscita");
                return;
            default:
                Console.WriteLine("scelta non valida");
                break;
        }
        goto iniz;
    }
}