//Zad.8

/*

public class Item
{
    public string Name { get; }
    public int PointHeal { get; }
    public int Quantity { get; set; }

    public Item(string name, int pointHeal, int quantity)
    {
        Name = name;
        PointHeal = pointHeal;
        Quantity = quantity;
    }

    public int useOne()
    {
        if (Quantity > 0)
        {
            return Quantity--;
        }
        else
        {
            Console.WriteLine("Nie możesz użyć przedmiotu jeżeli jego ilośc wynosi 0");
            return 0;
        }
    }

    public int addItem()
    {
        return (Quantity + 1);
    }

}

*/

//Zad.9

public class Item
{
    public string Name { get; }
    public int PointHeal { get; }
    public int Quantity { get; set; }

    public Item(string name, int pointHeal, int quantity)
    {
        Name = name;
        PointHeal = pointHeal;
        Quantity = quantity;
    }

    public int useOne()
    {
        if (Quantity > 0)
        {
            return Quantity--;
        }
        else
        {
            Console.WriteLine("Nie możesz użyć przedmiotu jeżeli jego ilośc wynosi 0");
            return 0;
        }
    }

    public int addItem()
    {
        return (Quantity + 1);
    }

}