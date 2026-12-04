
using System;
using System.Collections.Generic;

class Mezzo
{
    private string targa;
    private string modello;
    private double tariffaGiornaliera;
    private int kmTotali;

    public string Targa
    {
        get { return targa; }
        set { targa=value; }
    }

    public string Modello
    {
        get { return modello; }
        set { modello=value; }
    }

    public double TariffaGiornaliera
    {
        get { return tariffaGiornaliera; }
        set { tariffaGiornaliera=value; }
    }

    public int KmTotali
    {
        get { return kmTotali; }
        set { kmTotali=value; }
    }

    public Mezzo(string targa,string modello,double tariffaGiornaliera,int kmTotali)
    {
        Targa=targa;
        Modello=modello;
        TariffaGiornaliera=tariffaGiornaliera;
        KmTotali=kmTotali;
    }

    public virtual double CostoNoleggio(int giorni)
    {
        return TariffaGiornaliera*giorni;
    }

    public bool NecessitaRevisione()
    {
        return KmTotali>=20000;
    }

    public override string ToString()
    {
        return $"[{Targa}] {Modello} - {TariffaGiornaliera:F2} euro/giorno - km: {KmTotali}";
    }
}

class MezzoElettrico:Mezzo
{
    private int autonomiaKm;

    public int AutonomiaKm
    {
        get { return autonomiaKm; }
        set { autonomiaKm=value; }
    }

    public MezzoElettrico(string targa,string modello,double tariffaGiornaliera,int kmTotali,int autonomiaKm) : base(targa,modello,tariffaGiornaliera,kmTotali)
    {
        AutonomiaKm=autonomiaKm;
    }

    public override double CostoNoleggio(int giorni)
    {
        double costo=base.CostoNoleggio(giorni);

        if(giorni>=7)
            costo+=25;
        else
            costo+=5*giorni;

        return costo;
    }

    public override string ToString()
    {
        return base.ToString()+$" - autonomia: {AutonomiaKm} km";
    }
}

class Autonoleggio
{
    private List<Mezzo> flotta;

    public Autonoleggio()
    {
        flotta=new List<Mezzo>();
    }

    public void AggiungiMezzo(Mezzo mezzo)
    {
        flotta.Add(mezzo);
    }

    public Mezzo MezzoPiuEconomico(int giorni)
    {
        if(flotta.Count==0)
            return null;

        Mezzo economico=flotta[0];

        foreach(Mezzo m in flotta)
        {
            if(m.CostoNoleggio(giorni)<economico.CostoNoleggio(giorni))
            {
                economico=m;
            }
        }

        return economico;
    }

    public int RimuoviDaRevisionare()
    {
        int rimossi=0;

        for(int i=flotta.Count-1;i>=0;i--)
        {
            if(flotta[i].NecessitaRevisione())
            {
                flotta.RemoveAt(i);
                rimossi++;
            }
        }

        return rimossi;
    }

    public List<Mezzo> PreventivoGruppo(int numMezzi,int giorni,double budget)
    {
        List<Mezzo> candidati=new List<Mezzo>();

        foreach(Mezzo m in flotta)
        {
            if(!m.NecessitaRevisione())
            {
                candidati.Add(m);
            }
        }

        if(candidati.Count<numMezzi)
            return new List<Mezzo>();

        List<Mezzo> scelti=new List<Mezzo>();
        double totale=0;

        for(int i=0;i<numMezzi;i++)
        {
            Mezzo economico=candidati[0];

            foreach(Mezzo m in candidati)
            {
                if(m.CostoNoleggio(giorni)<economico.CostoNoleggio(giorni))
                {
                    economico=m;
                }
            }

            scelti.Add(economico);
            totale+=economico.CostoNoleggio(giorni);

            candidati.Remove(economico);
        }

        if(totale>budget)
            return new List<Mezzo>();

        return scelti;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Autonoleggio autonoleggio=new Autonoleggio();

        autonoleggio.AggiungiMezzo(
            new Mezzo("AB123CD","Fiat Panda",40.00,15230));

        autonoleggio.AggiungiMezzo(
            new MezzoElettrico("EF456GH","Tesla Model 3",60.00,8000,350));

        autonoleggio.AggiungiMezzo(
            new Mezzo("IJ789KL","Ford Fiesta",35.00,21000));

        autonoleggio.AggiungiMezzo(
            new MezzoElettrico("MN012OP","Nissan Leaf",50.00,15000,250));

        Mezzo m=autonoleggio.MezzoPiuEconomico(5);
        Console.WriteLine("Mezzo più economico:");
        Console.WriteLine(m);

        int rimossi=autonoleggio.RimuoviDaRevisionare();
        Console.WriteLine("Mezzi rimossi: "+rimossi);

        List<Mezzo> preventivo=autonoleggio.PreventivoGruppo(2,3,200);

        Console.WriteLine("Preventivo gruppo:");

        foreach(Mezzo mezzo in preventivo)
        {
            Console.WriteLine(mezzo);
        }
    }
}
