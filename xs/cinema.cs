class Prenotazione
{
    string cliente;
    int fila, posto;
    DateOnly data;
    TimeOnly tempo;
    public Prenotazione(string c, int f, int p, DateOnly d, TimeOnly t)
    {
        cliente=c;
        fila=f;        
        posto=p;
        data=d;        
        tempo=t;
    }

    string Cliente { get => cliente; set => cliente = value; }
    int Fila { get => fila; set => fila = value; }
    int Posto { get => posto; set => posto = value; }
    DateOnly Data { get => data; set => data = value; }
    TimeOnly Tempo { get => tempo; set => tempo = value; }

}

class Sala
{
    int numero_file;
    int posti_per_fila;
    List<List <bool>> posti;
    int postiDispoinibili;
    public Sala(int n, int p)
    {
        numero_file=n;
        posti_per_fila=p;
        posti=new List<List<bool>>();
        postiDispoinibili = n * p;
        for (int i = 0; i < numero_file; i++)
        {
            posti.Add(new List<bool>());
            for (int j = 0; j < posti_per_fila; j++)
            {
                posti[i].Add(false);
            }
        }
    }

    public int NumeroFile { get => numero_file; private set => numero_file = value; }
    public int PostiPerFila { get => posti_per_fila; private set => posti_per_fila = value; }

    public bool Posto(int fila, int posto)
    {
        if (fila < 0 || fila >= numero_file || posto < 0 || posto >= posti_per_fila)
        {
            throw new PrenotazioneException("Fila o posto non valido.");
        }

        return posti[fila][posto];
    }

    public void PrenotaPosto(int fila, int posto)
    {
        if (postiDispoinibili <= 0)
            throw new SalaPienaException("La sala è piena.");
        
        if (fila < 0 || fila >= numero_file || posto < 0 || posto >= posti_per_fila)
            throw new PrenotazioneException("Fila o posto non valido.");
        

        if(Posto(fila,posto))
            throw new PostoOccupatoException("Il posto è già occupato.");
        

        posti[fila][posto] = true;
        postiDispoinibili--;
    }

    public void StampaSala()
    {
        Console.WriteLine("Stato della sala:");
        for (int i = 0; i < numero_file; i++)
        {
            for (int j = 0; j < posti_per_fila; j++)
            {
                Console.Write(posti[i][j] ? "[X]" : "[ ]");
            }
            Console.WriteLine();
        }
    }

    public void CancellaPrenotazione(int fila, int posto)
    {
        if (fila < 0 || fila >= numero_file || posto < 0 || posto >= posti_per_fila)
        {
            throw new PrenotazioneException("Fila o posto non valido.");
        }

        if (!Posto(fila,posto))
            throw new PrenotazioneInesistenteException("La prenotazione non esiste.");

        posti[fila][posto] = false;
        postiDispoinibili++;
    }


}


class Spettacolo
{
    string titolo;
    DateOnly data;
    TimeOnly tempo;
    Sala sala;
    List<Prenotazione> prenotazioni;

    public Spettacolo(string t, DateOnly d, TimeOnly te, Sala s)
    {
        titolo=t;
        data=d;
        tempo=te;
        sala=s;
        prenotazioni=new List<Prenotazione>();
    }

    public void Prenota(string cliente, int fila, int posto)
    {

        if (fila < 0 || fila >= sala.NumeroFile || posto < 0 || posto >= sala.PostiPerFila)
        {
            throw new PrenotazioneException("Fila o posto non valido.");
        }

        if (sala.Posto(fila, posto))
        {
            throw new PostoOccupatoException("Il posto è già occupato.");
        }

        Prenotazione prenotazione = new Prenotazione(cliente, fila, posto, data, tempo);
        prenotazioni.Add(prenotazione);
        sala.PrenotaPosto(fila, posto);
    }

    public void StampaPrenotazioni()
    {
        Console.WriteLine($"Prenotazioni per lo spettacolo '{titolo}' il {data} alle {tempo}:");
        foreach (Prenotazione p in prenotazioni)
        {
            Console.WriteLine($"Cliente: {p.Cliente}, Fila: {p.Fila}, Posto: {p.Posto}");
        }
    }

    public void StampaSala()
    {
        sala.StampaSala();
    }

    public void CancellaPrenotazione(string cliente)
    {
        foreach (Prenotazione p in prenotazioni)
        {
            if (p.Cliente == cliente)
            {
                prenotazioni.Remove(p);
                sala.CancellaPrenotazione(p.Fila, p.Posto);
                return;
            }
        }

    }

    public string ToString()
    {
        return $"Titolo: {titolo}, Data: {data}, Tempo: {tempo}";
    }



}

class PrenotazioneException:Exception
{
    public PrenotazioneException(string message):base(message)
    {
        
    }
}

class SalaPienaException:Exception
{
    public SalaPienaException(string message):base(message)
    {
        
    }
}

class PrenotazioneInesistenteException:Exception
{
    public PrenotazioneInesistenteException(string message):base(message)
    {
        
    }
}

class PostoOccupatoException:Exception
{
    public PostoOccupatoException(string message):base(message)
    {
        
    }
}

class Program
{
    public void Main()
    {
        
        List<Spettacolo> spettacoli=new List<Spettacolo>();
        
        for(int i=0;i<3;i++)
        {
            string titolo="spettacolo "+(i+1);
            DateOnly data=new DateOnly(2026,12,19+i);
            TimeOnly tempo=new TimeOnly(14+i*(i+2),0);
            Sala sala=new Sala((i+2)*2,10);
            Spettacolo spettacolo=new Spettacolo(titolo,data,tempo,sala);
            spettacoli.Add(spettacolo);
        }
        iniz:
        Console.WriteLine("scegli cosa fare:\n1)Vedere gli spettacoli disponibili\n2) Prenotare un posto\n3) Visualizzare lo stato della sala\n4) Visualizzare le prenotazioni\n5) Cancellare una prenotazione\n0) Esci");
        switch(Console.ReadLine())
        {
            case "1":
                for(int i=0;i<spettacoli.Count;i++)
                {
                    Console.WriteLine($"{i+1}) {spettacoli[i].ToString()}");
                }
                break;
            case "2":
                Console.WriteLine("Inserisci il numero dello spettacolo:");
                int numSpettacolo=int.Parse(Console.ReadLine())-1;
                Console.WriteLine("Inserisci il tuo nome:");
                string cliente=Console.ReadLine();
                Console.WriteLine("Inserisci la fila:");
                int fila=int.Parse(Console.ReadLine());
                Console.WriteLine("Inserisci il posto:");
                int posto=int.Parse(Console.ReadLine());
                try{
                    spettacoli[numSpettacolo].Prenota(cliente,fila,posto);
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                break;
            case "3":
                Console.WriteLine("Inserisci il numero dello spettacolo:");
                numSpettacolo=int.Parse(Console.ReadLine())-1;
                spettacoli[numSpettacolo].StampaSala();
                break;
            case "4":
                Console.WriteLine("Inserisci il numero dello spettacolo:");
                numSpettacolo=int.Parse(Console.ReadLine())-1;
                spettacoli[numSpettacolo].StampaPrenotazioni();
                break;
            case "5":
                Console.WriteLine("Inserisci il numero dello spettacolo:");
                numSpettacolo=int.Parse(Console.ReadLine())-1;
                Console.WriteLine("Inserisci il tuo nome:");
                cliente=Console.ReadLine();
                try{
                spettacoli[numSpettacolo].CancellaPrenotazione(cliente);
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Scelta non valida.");
                break;
        }
        goto iniz;


    }


}