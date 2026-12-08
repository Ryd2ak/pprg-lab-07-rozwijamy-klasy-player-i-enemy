//Zad.1

/*
public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;

    }

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}

*/

//zad.2

/*
public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}
*/

//Zad.3

/*
public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}
*/

//Zad.4

/*
public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}
*/

//Zad.5

/*

public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}

*/

//Zad.6

/*public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }
}

*/

//Zad.7

/*
public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public List<Item> healItems = new List<Item>
{
    new Item("Kurczak",100,5),
    new Item("Zupka chińska", 50, 2),
    new Item("Chleb z masłem i cukrem",10, 0),
    new Item("Gulasz", 70,2),
    new Item("Ciastka",5,10)
};

    public Player(string name, int health, int maxHealth, int gold)
    {
        Name = name;
        Health = health;
        MaxHealth = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }

    public void addItem()
    {
        Console.WriteLine("\n=== Dodawanie przedmiotu ===");
        bool exist = false;
        int indexifexist = 0;
        Console.Write("Nazwa przedmiotu który chcesz dodać: ");
        string name = Console.ReadLine()!;
        Console.Write("Ile odnawia HP: ");
        int HPHeal = choice();
        Console.Write("Podaj ilość: ");
        int quantity = choice();
        Item newItem = new Item(name, HPHeal, quantity);
        foreach (Item item in healItems)
        {
            if (item.Name == name)
            {
                exist = true;
                indexifexist = healItems.IndexOf(item);
            }
        }
        if (exist)
        {
            Console.WriteLine("Taki przedmiot już jest\n");
        }
        else
        {
            healItems.Add(newItem);
            Console.WriteLine($"Do plecaka dodano przedmiot o nazwie: {name}, który leczy: {HPHeal} obrażeń, jego ilość wynosi: {quantity}\n");
        }

    }

    public void bagpackShow()
    {
        int index = 1;
        Console.WriteLine("\n=== Zawartość plecaka ===");
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }
        Console.WriteLine();
    }

    public void useItem()
    {
        Console.WriteLine("\n=== Użyj przedmiotu ===");
        int index = 1;
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }

        Console.Write("Którego przedmiotu chcesz użyć: ");
        int itemChoice = choiceItem();
        Item curentitem = healItems[itemChoice - 1];

        if (healItems.Contains(curentitem) && curentitem.Quantity > 0)
        {
            if (Health + curentitem.PointHeal > MaxHealth)
            {
                Health = MaxHealth;
                if (curentitem.useOne() == 0)
                {

                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");
                }

            }
            else
            {
                Health += curentitem.PointHeal;
                if (curentitem.useOne() == 0)
                {
                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");

                }
            }
        }
        else
        {
            Console.WriteLine("Nie możesz użyć tego przedmiotu\n");
        }
    }

    int choice()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice < 0)
                {
                    Console.WriteLine("Wartości nie mogą być ujemne");
                }
                return choice;
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }

    int choiceItem()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice >= 1 && choice <= healItems.Count)
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("Wybór jest z poza listy");
                }
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }
}

*/

//Zad.8

/*

public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public List<Item> healItems = new List<Item>
{
    new Item("Kurczak",100,5),
    new Item("Zupka chińska", 50, 2),
    new Item("Chleb z masłem i cukrem",10, 0),
    new Item("Gulasz", 70,2),
    new Item("Ciastka",5,10)
};

    public Player(string name, int health, int maxHealth, int gold)
    {
        Name = name;
        Health = health;
        MaxHealth = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }

    public void addItem()
    {
        Console.WriteLine("\n=== Dodawanie przedmiotu ===");
        bool exist = false;
        int indexifexist = 0;
        Console.Write("Nazwa przedmiotu który chcesz dodać: ");
        string name = Console.ReadLine()!;
        Console.Write("Ile odnawia HP: ");
        int HPHeal = choice();
        Console.Write("Podaj ilość: ");
        int quantity = choice();
        Item newItem = new Item(name, HPHeal, quantity);
        foreach (Item item in healItems)
        {
            if (item.Name == name)
            {
                exist = true;
                indexifexist = healItems.IndexOf(item);
            }
        }
        if (exist)
        {
            Console.WriteLine("Taki przedmiot już jest\n");
        }
        else
        {
            healItems.Add(newItem);
            Console.WriteLine($"Do plecaka dodano przedmiot o nazwie: {name}, który leczy: {HPHeal} obrażeń, jego ilość wynosi: {quantity}\n");
        }

    }

    public void bagpackShow()
    {
        int index = 1;
        Console.WriteLine("\n=== Zawartość plecaka ===");
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }
        Console.WriteLine();
    }

    public void useItem()
    {
        Console.WriteLine("\n=== Użyj przedmiotu ===");
        int index = 1;
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }

        Console.Write("Którego przedmiotu chcesz użyć: ");
        int itemChoice = choiceItem();
        Item curentitem = healItems[itemChoice - 1];

        if (healItems.Contains(curentitem) && curentitem.Quantity > 0)
        {
            if (Health + curentitem.PointHeal > MaxHealth)
            {
                Health = MaxHealth;
                if (curentitem.useOne() == 0)
                {

                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");
                }

            }
            else
            {
                Health += curentitem.PointHeal;
                if (curentitem.useOne() == 0)
                {
                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");

                }
            }
        }
        else
        {
            Console.WriteLine("Nie możesz użyć tego przedmiotu\n");
        }
    }

    int choice()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice < 0)
                {
                    Console.WriteLine("Wartości nie mogą być ujemne");
                }
                return choice;
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }

    int choiceItem()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice >= 1 && choice <= healItems.Count)
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("Wybór jest z poza listy");
                }
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }
}

*/

//Zad.9

public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;
    public int EscapeChance { get; set; } = 5;

    public List<Item> healItems = new List<Item>
{
    new Item("Kurczak",100,5),
    new Item("Zupka chińska", 50, 2),
    new Item("Chleb z masłem i cukrem",10, 0),
    new Item("Gulasz", 70,2),
    new Item("Ciastka",5,10)
};

    public Player(string name, int health, int maxHealth, int gold)
    {
        Name = name;
        Health = health;
        MaxHealth = maxHealth;
        Gold = gold;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                Health -= damage;
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przegrałeś");
                }

                Console.WriteLine($"Przeciwnik zadał: {damage} odbrażeń, aktualne punkty życia: {Health}");
            }
            else if (damage < 0)
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz dostać obrażeń poniewasz nie żyjesz");
        }
    }

    public void Heal(int amount)
    {
        if (amount >= 0)
        {
            if (Health + amount > MaxHealth)
            {
                Health = MaxHealth;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
            else
            {
                Health += amount;
                Console.WriteLine($"Aktualne zdrowie {Name}: {Health}");
            }
        }
        else if (amount < 0)
        {
            Console.WriteLine("Nie możesz zrobić ujemnego leczenia");
        }

    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void LevelingUp(int newExperience)
    {
        if (newExperience >= 0)
        {
            Experience += newExperience;
            while (true)
            {
                if (Experience >= 100)
                {
                    Experience -= 100;
                    Level++;
                    MaxHealth += 10;
                    Health = MaxHealth;
                }
                else
                {
                    Console.WriteLine($"Twój aktualny Level: {Level}, ilość doświadczeia: {Experience}");
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Nie może być ujemnego doświadczenia");
        }

    }

    public void addItem()
    {
        Console.WriteLine("\n=== Dodawanie przedmiotu ===");
        bool exist = false;
        int indexifexist = 0;
        Console.Write("Nazwa przedmiotu który chcesz dodać: ");
        string name = Console.ReadLine()!;
        Console.Write("Ile odnawia HP: ");
        int HPHeal = choice();
        Console.Write("Podaj ilość: ");
        int quantity = choice();
        Item newItem = new Item(name, HPHeal, quantity);
        foreach (Item item in healItems)
        {
            if (item.Name == name)
            {
                exist = true;
                indexifexist = healItems.IndexOf(item);
            }
        }
        if (exist)
        {
            Console.WriteLine("Taki przedmiot już jest\n");
        }
        else
        {
            healItems.Add(newItem);
            Console.WriteLine($"Do plecaka dodano przedmiot o nazwie: {name}, który leczy: {HPHeal} obrażeń, jego ilość wynosi: {quantity}\n");
        }

    }

    public void bagpackShow()
    {
        int index = 1;
        Console.WriteLine("\n=== Zawartość plecaka ===");
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }
        Console.WriteLine();
    }

    public void useItem()
    {
        Console.WriteLine("\n=== Użyj przedmiotu ===");
        int index = 1;
        foreach (Item item in healItems)
        {
            Console.WriteLine($"{index}.Nazwa: {item.Name}, Leczy: {item.PointHeal}, Ilość: {item.Quantity}");
            index++;
        }

        Console.Write("Którego przedmiotu chcesz użyć: ");
        int itemChoice = choiceItem();
        Item curentitem = healItems[itemChoice - 1];

        if (healItems.Contains(curentitem) && curentitem.Quantity > 0)
        {
            if (Health + curentitem.PointHeal > MaxHealth)
            {
                Health = MaxHealth;
                if (curentitem.useOne() == 0)
                {

                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");
                }

            }
            else
            {
                Health += curentitem.PointHeal;
                if (curentitem.useOne() == 0)
                {
                }
                else
                {
                    Console.WriteLine($"Zostałeś uleczony twoje HP: {Health}, akutalna ilość {curentitem.Name}: {curentitem.Quantity}\n");

                }
            }
        }
        else
        {
            Console.WriteLine("Nie możesz użyć tego przedmiotu\n");
        }
    }

    int choice()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice < 0)
                {
                    Console.WriteLine("Wartości nie mogą być ujemne");
                }
                return choice;
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }

    int choiceItem()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine()!, out int choice))
            {
                if (choice >= 1 && choice <= healItems.Count)
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("Wybór jest z poza listy");
                }
            }
            else
            {
                Console.WriteLine("Podaj liczbę nie tekst");
            }
        }
    }

    public bool Escepe()
    {
        Random random = new Random();
        int number = random.Next(1, 21);

        if (EscapeChance >= number)
        {
            return true;
        }
        else
        {

            return false;
        }
    }
}

