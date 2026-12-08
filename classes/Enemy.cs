//zad.1

/*
public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
*/

//Zad.2

/*
public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
*/

//Zad.3

/*
public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
*/

//Zad.4

/*

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}

*/

//Zad.5

/*

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}

*/

//Zad.6

/*

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}

*/

//Zad.7

/*
public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
*/

//Zad.8

/*

using System.Diagnostics.Contracts;

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }
    public int TypeDamage { get; }
    public int DefenceChance { get; }
    public int EscapeChance { get; }
    public int GoldReword { get; }
    public bool InDefence { get; set; } = false;

    public Enemy(string name, int health, int damage, int typeDamage, int defenceChance, int escapeChance, int goldReword)
    {
        Name = name;
        Health = health;
        Damage = damage;
        TypeDamage = typeDamage;
        DefenceChance = defenceChance;
        EscapeChance = escapeChance;
        GoldReword = goldReword;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                if (InDefence)
                {
                    Health -= damage;
                }
                else
                {
                    Health = (damage / 2);
                }
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public int MakeDamage()
    {
        int damage = 0;
        switch (TypeDamage)
        {
            case 1:
                Console.WriteLine("z piąchy");
                damage = 5 + Damage;
                break;

            case 2:
                Console.WriteLine("Z maczugi");
                damage = 10 + Damage;
                break;

            case 3:
                Console.WriteLine("Płomień ognisty siarczysty");
                damage = 20 + Damage;
                break;
            case 4:
                Console.WriteLine("Pazurami też można");
                damage = 15 + Damage;
                break;
            default:
                Console.WriteLine("Defultowe obrażenia");
                damage = Damage;
                break;
        }
        return damage;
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

    public bool Defence()
    {
        Random random = new Random();
        int number = random.Next(1, 21);

        if (DefenceChance >= number)
        {
            InDefence = true;
            return true;
        }
        else
        {
            InDefence = false;
            return false;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public int Reward()
    {
        if (IsAlive())
        {
            return 0;
        }
        else
        {
            return GoldReword;
        }
    }
}

*/

//Zad.9

using System.Diagnostics.Contracts;

public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }
    public int TypeDamage { get; }
    public int DefenceChance { get; }
    public int EscapeChance { get; }
    public int GoldReword { get; }
    public bool InDefence { get; set; } = false;

    public Enemy(string name, int health, int damage, int typeDamage, int defenceChance, int escapeChance, int goldReword)
    {
        Name = name;
        Health = health;
        Damage = damage;
        TypeDamage = typeDamage;
        DefenceChance = defenceChance;
        EscapeChance = escapeChance;
        GoldReword = goldReword;
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive())
        {
            if (damage >= 0)
            {
                if (InDefence)
                {
                    Health -= damage;
                }
                else
                {
                    Health = Health - (damage / 2);
                }
                if (Health <= 0)
                {
                    Health = 0;
                    Console.WriteLine("Przeciwnik pokonany");
                }
                else
                {
                    Console.WriteLine($"Zadane obreżania dla {Name}: {damage}, aktualne punkty życia: {Health}");
                }
            }
            else
            {
                Console.WriteLine("Nie możesz zadać ujemnych obrażeń");
            }
        }
        else
        {
            Console.WriteLine("Nie możesz zadać obrażnia przeciwnikowi który nie zyje");
        }
    }

    public int MakeDamage()
    {
        int damage = 0;
        switch (TypeDamage)
        {
            case 1:
                Console.WriteLine("z piąchy");
                damage = 5 + Damage;
                break;

            case 2:
                Console.WriteLine("Z maczugi");
                damage = 10 + Damage;
                break;

            case 3:
                Console.WriteLine("Płomień ognisty siarczysty");
                damage = 20 + Damage;
                break;
            case 4:
                Console.WriteLine("Pazurami też można");
                damage = 15 + Damage;
                break;
            default:
                Console.WriteLine("Defultowe obrażenia");
                damage = Damage;
                break;
        }
        return damage;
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

    public bool Defence()
    {
        Random random = new Random();
        int number = random.Next(1, 21);

        if (DefenceChance >= number)
        {
            InDefence = true;
            return true;
        }
        else
        {
            InDefence = false;
            return false;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public int Reward()
    {
        if (IsAlive())
        {
            return 0;
        }
        else
        {
            return GoldReword;
        }
    }
}
