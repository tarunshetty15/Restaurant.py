using System;

abstract class Dessert
{
    public void addTopping(string topping)
    {
        Console.WriteLine($"Adding {topping} to the dessert.");
    }

    public abstract void Serve();
    public abstract void prepare();
}

class Cake : Dessert
{
    public override void Serve()
    {
        Console.WriteLine("Serving the cake with a slice.");
    }

    public override void prepare()
    {
        Console.WriteLine("Preparing the cake.");
    }
}

class Pie : Dessert
{
    public override void Serve()
    {
        Console.WriteLine("Serving the pie with a scoop of ice cream.");
    }

    public override void prepare()
    {
        Console.WriteLine("Preparing the pie.");
    }
}

class IceCream : Dessert
{
    public override void Serve()
    {
        Console.WriteLine("Serving the ice cream in a bowl.");
    }

    public override void prepare()
    {
        Console.WriteLine("Preparing the ice cream.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Dessert myDessert = new Cake();
        myDessert.prepare();
        myDessert.addTopping("chocolate chips");
        myDessert.Serve();

        myDessert = new Pie();
        myDessert.prepare();
        myDessert.addTopping("whipped cream");
        myDessert.Serve();

        myDessert = new IceCream();
        myDessert.prepare();
        myDessert.addTopping("sprinkles");
        myDessert.Serve();
    }
}
