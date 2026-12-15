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

class 