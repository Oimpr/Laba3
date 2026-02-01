using System;
using System.Reflection;

public class Diler
{
	private string name;
	private string adres;
	private string number;
	public string Name
	{
		get { return name; } set { name = value; }
	}
    public string Adres
    {
        get { return adres; }
        set { adres = value; }
    }
    public string Number
    {
        get { return number; }
        set { number = value; }
    }

    public Diler()
	{
        Name = "Trinity";
        Adres = "Sadovaya 165";
        Number = "+79871345566";
	}
    public Diler(string name)
    {
        this.name = name;
        Adres = "Pobedy 85";
        Number = "+78005553535";
    }
    public Diler(string name, string adres, string number)
    {
        this.name = name;
        Adres = adres;
        Number = number;
    }
    public Diler(Diler diler1)
    {
        this.name = diler1.name;
        this.adres = diler1.adres;
        this.number = diler1.number;
    }
    public void Print()
    {
        Console.WriteLine($"Название дилера {name}");
        Console.WriteLine($"Адрес дилера {adres}");
        Console.WriteLine($"Номер дилера {number}");
    }
}
