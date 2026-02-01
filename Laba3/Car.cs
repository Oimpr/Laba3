using System;

public class Car
{
	private string marka;
	private string model;
	private int cost;
	public string Marka 
	{
		get { return marka; }
		set { marka = value; }
	}
    public string Model 
	{
        get { return model; }
        set { model = value; }
    }
    public int Cost 
	{
        get { return cost; }
        set { cost = value; }
    }


    public Car()
	{
		marka = "BMW";
		model = "X5";
		cost = 3000000;
	}
	
	public Car(string marka)
	{
		this.marka = marka;
		marka = "Porshe";
		model = "911";
		cost = 5000000;
	}

	public Car(string marka, string model, int cost)
	{
		this.marka = marka;
		this.model = model;
		this.cost = cost;
	}
	public Car(Car car1)
	{
		this.marka = car1.marka;
		this.model = car1.model;
		this.cost = car1.cost;
	}
	public void Print()
	{
        Console.WriteLine($"Стоимость машины {cost}");
        Console.WriteLine($"Марка машины {marka}");
        Console.WriteLine($"Модель машины {model}");
    }
}
