//zad.1

/*
Player player = new Player("Maciek", 100, 25);
Enemy goblin = new Enemy("Goblin", 5, 8);

Console.WriteLine($"{player.Name} spotyka {goblin.Name}.");

goblin.TakeDamage(12);
Console.WriteLine($"{goblin.Name} ma {goblin.Health} HP.");

if (goblin.IsAlive())
{
    player.TakeDamage(goblin.Damage);
    Console.WriteLine($"{player.Name} ma {player.Health} HP.");

}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
    player.LevelingUp(10);
}
*/

//Zad.2

/*
Player player = new Player("Maciek", 100, 25);
Enemy goblin = new Enemy("Goblin", 5, 8);

Console.WriteLine($"{player.Name} spotyka {goblin.Name}.");

goblin.TakeDamage(12);
Console.WriteLine($"{goblin.Name} ma {goblin.Health} HP.");

if (goblin.IsAlive())
{
    player.TakeDamage(goblin.Damage);
    Console.WriteLine($"{player.Name} ma {player.Health} HP.");

}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
    player.LevelingUp(10);
}
*/

//Zad.3

/*
Player player = new Player("Maciek", 100, 25);
Player player1 = new Player("Bartek", 100, 50);
Enemy goblin = new Enemy("Goblin", 5, 8);
Enemy Ork = new Enemy("Ork", 70, 15);

Console.WriteLine($"Punkty zdrowia gracza {player.Name}: {player.Health}");
Console.WriteLine($"Punkty zdrowia przecinwika {goblin.Name}: {goblin.Health}");
Console.WriteLine($"{player1.Name} spotyka {Ork.Name}.");
Console.WriteLine($"Punkty zdrowia gracza {player1.Name}: {player1.Health}");
Console.WriteLine($"{player.Name} spotyka {goblin.Name}.");


goblin.TakeDamage(12);
Console.WriteLine($"{goblin.Name} ma {goblin.Health} HP.");

if (goblin.IsAlive())
{
    player.TakeDamage(goblin.Damage);
    Console.WriteLine($"{player.Name} ma {player.Health} HP.");

}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
    player.LevelingUp(10);
}
Console.WriteLine($"Punkty zdrowia gracza {player.Name}: {player.Health}");
Console.WriteLine($"Punkty zdrowia przecinwika {goblin.Name}: {goblin.Health}");
Console.WriteLine($"{player1.Name} spotyka {Ork.Name}.");
Console.WriteLine($"Punkty zdrowia gracza {player1.Name}: {player1.Health}");

Console.WriteLine();

Console.WriteLine($"Punkty zdrowia gracza {player.Name}: {player.Health}");
Console.WriteLine($"Punkty zdrowia przecinwika {goblin.Name}: {goblin.Health}");
Console.WriteLine($"{player1.Name} spotyka {Ork.Name}.");
Console.WriteLine($"Punkty zdrowia gracza {player1.Name}: {player1.Health}");
Console.WriteLine($"Punkty zdrowia przecinwika {Ork.Name}: {Ork.Health}");

Ork.TakeDamage(12);
Console.WriteLine($"{Ork.Name} ma {Ork.Health} HP.");

if (Ork.IsAlive())
{
    player1.TakeDamage(Ork.Damage);
    Console.WriteLine($"{player1.Name} ma {player1.Health} HP.");

}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
    player1.LevelingUp(10);
}
Console.WriteLine($"Punkty zdrowia gracza {player.Name}: {player.Health}");
Console.WriteLine($"Punkty zdrowia przecinwika {goblin.Name}: {goblin.Health}");
Console.WriteLine($"{player1.Name} spotyka {Ork.Name}.");
Console.WriteLine($"Punkty zdrowia gracza {player1.Name}: {player1.Health}");
*/

//Zad.4

/*
List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30,8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork",70,15),
    new Enemy("Slime",0,5),
    new Enemy("Dragon",200,20)
};
int enemiesHealthSum = 0;
int enemyBiggestHPHealth = enemies[0].Health;
string enemyBiggestHPName = enemies[0].Name;
int deadEnemy = 0;

Console.WriteLine("Żywi przeciwnicy:");
foreach (Enemy enemy in enemies)
{
    if (enemy.IsAlive())
    {
        Console.WriteLine(enemy.Name);
    }
}
Console.WriteLine();
foreach (Enemy enemy in enemies)
{
    enemiesHealthSum += enemy.Health;
}
Console.WriteLine($"Suma punktów życia przeciwników: {enemiesHealthSum}");
foreach (Enemy enemy in enemies)
{
    if (enemy.Health > enemyBiggestHPHealth)
    {
        enemyBiggestHPHealth = enemy.Health;
        enemyBiggestHPName = enemy.Name;
    }
}
Console.WriteLine($"Przeciwnik z największą ilością życia: {enemyBiggestHPName}");
Console.WriteLine();
foreach (Enemy enemy in enemies)
{
    if (!(enemy.IsAlive()))
    {
        deadEnemy++;
    }
}
Console.WriteLine($"Pokonani przeciwnicy: {deadEnemy}");

*/

//Zad.5

/*

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30,8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork",70,15),
    new Enemy("Slime",0,5),
    new Enemy("Dragon",200,20)
};



Console.WriteLine("=== Symulator walki ===");
Console.WriteLine();
while (true)
{
    Console.WriteLine("=== Lista przeciwników ===");
    int index = 1;
    foreach (Enemy enemy in enemies)
    {
        Console.WriteLine($"{index}.{enemy.Name}");
        index++;
    }
    Console.WriteLine();
    Console.Write($"Którego przeciwika wybirasz(1-{enemies.Count}): ");
    if (int.TryParse(Console.ReadLine()!, out int wybor))
    {
        wybor--;
        if (wybor < 0)
        {
            Console.WriteLine("Wybór decyzji jest mniejszy niż zakres listy przeciwników.");
        }
        else if (wybor >= enemies.Count())
        {
            Console.WriteLine("Wybór decyzji jest większy niż zakres listy przeciwników");
        }
        else
        {
            Enemy curentEnemy = enemies[wybor];
            Console.WriteLine($"WYBÓR:{wybor}");
            string enemyName = enemies[wybor].Name;
            Console.WriteLine(enemyName);
            int enemyListNotOnList = 1;
            foreach (Enemy enemy in enemies)
            {
                if (enemy.Name == enemyName)
                {
                    if (enemy.IsAlive())
                    {
                        curentEnemy = enemy;
                        Console.WriteLine($"W liście jest {curentEnemy.Name}");
                        Console.Write("Ile chcesz zadać obrażeń: ");
                        if (int.TryParse(Console.ReadLine()!, out int damage))
                        {
                            curentEnemy.TakeDamage(damage);
                            Console.WriteLine($"Punkty zdrowia przecinikwa {curentEnemy.Name}: {curentEnemy.Health}");
                            Console.WriteLine();
                        }
                        else
                        {
                            Console.WriteLine("Podaj obrażenia w postaci liczby nie tekstu");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Przeciwnik nie żyje");
                    }
                }
                else
                {
                    if (enemyListNotOnList == enemies.Count && curentEnemy.Name == "")
                    {
                        Console.WriteLine("Na liście nie ma wybranego przeciwnika");
                    }

                }
            }


        }
    }
    else
    {
        Console.WriteLine("Wybór musi być liczbą nie tekstem");
    }
}

*/

//Zad.6

/*

Player player = new Player("Maciek", 100, 25);
string graczZyje = "";
string przecinikZyje = "";
int wybor = 0;
int tura = 1;

List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30,8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork",70,15),
    new Enemy("Slime",0,5),
    new Enemy("Dragon",200,20)
};

while (true)
{
    Console.WriteLine("=== Statystyki gracza ===");
    Console.WriteLine($"Imie: {player.Name}");
    Console.WriteLine($"Punkty życia: {player.Health}");
    Console.WriteLine($"Złoto: {player.Gold}\n");
    Console.WriteLine($"=== Lista przeciwników ===");
    int index = 1;
    foreach (Enemy enemy in enemies)
    {
        Console.WriteLine($"{index}.{enemy.Name}");
        index++;
    }
    Console.WriteLine();
    Console.Write($"Wybierz przeciwnika od (1-{enemies.Count}): ");
    if (int.TryParse(Console.ReadLine()!, out wybor))
    {
        if (wybor <= 0 || wybor >= enemies.Count + 1)
        {
            Console.WriteLine("Nie ma wybranego indexu na liście\n");
        }
        else if (!enemies[wybor - 1].IsAlive())
        {
            Console.WriteLine("Wybrany przeciwnik już nie żyje.\n");
        }
        else
        {
            break;
        }
    }
    else
    {
        Console.WriteLine("Wybór ma być liczbą nie tekstem");
    }
}

Enemy curentEnemy = enemies[wybor - 1];

while (player.IsAlive() && curentEnemy.IsAlive())
{

    Console.WriteLine($"=== Tura {tura} ===");
    Console.WriteLine("=== Statystyki gracza ===");
    Console.WriteLine($"Imie: {player.Name}");
    Console.WriteLine($"Punkty życia: {player.Health}");
    Console.WriteLine($"Złoto: {player.Gold}\n");
    Console.WriteLine("=== Statystyki przeciwnika ===");
    Console.WriteLine($"Imie: {curentEnemy.Name}");
    Console.WriteLine($"Punkty życia: {curentEnemy.Health}\n");

    curentEnemy.TakeDamage(10);
    if (curentEnemy.IsAlive())
    {
        player.TakeDamage(curentEnemy.Damage);
        if (player.IsAlive())
        {
            Console.WriteLine("Gracz żyje\n");
            Statystyki();

        }
        else
        {
            Console.WriteLine("Gracz nie żyje\n");
            Statystyki();
        }
    }
    else
    {
        Console.WriteLine("Przeciwnik nie żyje");
        Statystyki();

    }
    tura++;
}

if (player.IsAlive())
{
    Console.WriteLine("Gracz wygrał walkę");
    Statystyki();
}
else
{
    Console.WriteLine("Gracz przegrał walkę");
    Statystyki();
}

Console.WriteLine("KONIEC");

void Statystyki()
{
    graczZyje = player.IsAlive() ? "żyje" : "nie żyje";
    przecinikZyje = curentEnemy.IsAlive() ? "żyje" : "nie żyje";
    Console.WriteLine("=== Statystyki tury ===");
    Console.WriteLine("=== Staytstyki gracza ===");
    Console.WriteLine($"Imie: {player.Name}");
    Console.WriteLine($"Punkty życia: {player.Health}");
    Console.WriteLine($"Gracz: {graczZyje}");
    Console.WriteLine($"Złoto: {player.Gold}\n");
    Console.WriteLine("=== Statystyki przeciwnika ===");
    Console.WriteLine($"Imie: {curentEnemy.Name}");
    Console.WriteLine($"Punkty życia: {curentEnemy.Health}\n");
    Console.WriteLine($"Przeciwnik: {przecinikZyje}");
}

*/

//Zad.7

/*

Player player = new Player("Maciek", 80, 100, 25);
bool gameIsOn = true;
while (gameIsOn)
{
    Console.WriteLine("===Przedmioty lecznicze w plecaku ===");
    Console.WriteLine("1.Dodaj przedmiot");
    Console.WriteLine("2.Wyświetl ekwipunek");
    Console.WriteLine("3.Użyj przedmiotu");
    Console.WriteLine("4.Zakończ pracę programu");

    Console.Write("Wybierz decyzje od 1 do 3: ");

    switch (choice())
    {
        case 1:
            player.addItem();
            break;
        case 2:
            player.bagpackShow();
            break;
        case 3:
            player.useItem();
            break;
        case 4:
            Console.WriteLine("Koniec pracy programu");
            gameIsOn = false;
            break;
        default:
            Console.WriteLine("\nNie ma takiej opcji");
            break;
    }
}


int choice()
{
    while (true)
    {
        if (int.TryParse(Console.ReadLine()!, out int choice))
        {
            if (!(choice >= 1 && choice <= 4))
            {
                Console.Write("Wybierz decyje od 1 do 3: ");
            }
            else
            {
                return choice;
            }
        }
        else
        {
            Console.WriteLine("Wybór ma być liczbą nie tekstem");
        }
    }
}

*/

//Zad.8

/*

List<Enemy> activeEnemies = new List<Enemy>
{
    new Enemy("Goblin",    30,  3,  1,   3,   4,   15),
    new Enemy("Nietoperz", 20,  0,  4,   2,   6,   10),
    new Enemy("Ork",       70,  5,  2,   8,   1,   40),
    new Enemy("Slime",     15,  0,  1,   1,   2,   5),
    new Enemy("Dragon",    200, 0,  3,   10,  0,   150),
    new Enemy("Tchórz",    10,  1,  1,   20,  20,  5)   
};

Player player = new Player("Maciek", 80, 100, 25);

ShowEnemies();
Console.Write("Wybierz przeciwnika: ");
Enemy choosedEnemy = activeEnemies[choice(1, activeEnemies.Count) - 1];

Console.WriteLine();
Console.WriteLine("=== Akcje ===");
Console.WriteLine("1.Zostań zaatakowany przez przeciwnika");
Console.WriteLine("2.Broniący się przeciwnik");
Console.WriteLine("3.Ucieczka przeciwnika");
Console.WriteLine("4.Pokonaj przeciwnika (nagroda w złocie)");
Console.Write("Wybierz decyzje: ");

switch (choice(1, 4))
{
    case 1:
        player.TakeDamage(choosedEnemy.MakeDamage());
        break;

    case 2:
        if (choosedEnemy.Defence())
        {
            Console.WriteLine($"{choosedEnemy.Name} jest w defensywie");
        }
        else
        {
            Console.WriteLine($"{choosedEnemy.Name} nie zdążył się obronić");
        }
        Console.WriteLine($"InDefence: {choosedEnemy.InDefence}");
        choosedEnemy.TakeDamage(10);   // pokazuje, czy obrażenia zostały zmniejszone
        break;

    case 3:
        if (choosedEnemy.Escepe())
        {
            activeEnemies.Remove(choosedEnemy);
            Console.WriteLine($"{choosedEnemy.Name} uciekł z walki");
            ShowEnemies();
        }
        else
        {
            Console.WriteLine($"{choosedEnemy.Name} nie zdołał uciec");
        }
        break;

    case 4:
        choosedEnemy.TakeDamage(choosedEnemy.Health);
        Console.WriteLine($"Złoto przed: {player.Gold}");
        player.Gold += choosedEnemy.Reward();
        Console.WriteLine($"Złoto po: {player.Gold}");
        break;
}

void ShowEnemies()
{
    int index = 1;
    Console.WriteLine("=== Lista przeciwników ===");
    foreach (Enemy enemy in activeEnemies)
    {
        Console.WriteLine($"{index}.{enemy.Name} ({enemy.Health} HP)");
        index++;
    }
}

int choice(int min, int max)
{
    while (true)
    {
        if (int.TryParse(Console.ReadLine()!, out int value))
        {
            if (value >= min && value <= max)
            {
                return value;
            }
            Console.Write($"Wybierz od {min} do {max}: ");
        }
        else
        {
            Console.WriteLine("Wybór ma być liczbą nie tekstem");
        }
    }
}

*/

//Zad.9

bool gameIsOn = true;
int enemyKilled = 0;
Player player = new Player("Maciek", 80, 100, 25);
List<Enemy> activeEnemies = new List<Enemy>
{
    new Enemy("Goblin",    30,  3,  1,   3,   4,   15),
    new Enemy("Nietoperz", 20,  0,  4,   2,   6,   10),
    new Enemy("Ork",       70,  5,  2,   8,   1,   40),
    new Enemy("Slime",     15,  0,  1,   1,   2,   5),
    new Enemy("Dragon",    200, 0,  3,   10,  0,   150),
    new Enemy("Tchórz",    10,  1,  1,   20,  20,  5)
};
int howManyEnemies = activeEnemies.Count;

Console.WriteLine("=== Arena walki ===");
while (gameIsOn)
{
    bool fightIsOn = true;
    int index = 1;
    Console.WriteLine("=== Przeciwnicy do wyboru ===");
    foreach (Enemy enemy in activeEnemies)
    {
        Console.WriteLine($"{index}.{enemy.Name} ({enemy.Health} HP)");
        index++;
    }

    Enemy enemyChoice = activeEnemies[EnemyChoice() - 1];
    Console.WriteLine($"Jako przeciwnika wybrałeś: {enemyChoice.Name}");
    Console.WriteLine("Walka się zaczyna!\n");

    while (fightIsOn)
    {
        Console.WriteLine("=== Gracz ===");
        Console.WriteLine($"Nazwa: {player.Name}, Zdrowie: {player.Health}/{player.MaxHealth}, Złoto: {player.Gold}, Poziom: {player.Level}, Doświadczenie: {player.Experience}\n");
        Console.WriteLine("=== Przeciwnik ===");
        Console.WriteLine($"Przeciwnik: {enemyChoice.Name}, Zdrowie: {enemyChoice.Health}, Podstawowe obrażenia: {enemyChoice.Damage}, Typ obrażeń: {enemyChoice.TypeDamage}\n");
        Console.WriteLine("=== Decyzje do wyboru ===");
        Console.WriteLine("1.Atak");
        Console.WriteLine("2.Użyj przedmiotu");
        Console.WriteLine("3.Ucieczka");

        switch (DecisionChoice())
        {
            case 1:
                enemyChoice.TakeDamage(10);
                break;
            case 2:
                player.useItem();
                break;
            case 3:
                if (player.Escepe())
                {
                    Console.WriteLine("Uciekłeś z walki\n");
                    fightIsOn = false;
                }
                else
                {
                    Console.WriteLine("Nie udało ci się uciec");
                }
                break;
        }

        if (!fightIsOn) continue;

        if (!enemyChoice.IsAlive())
        {
            int reward = enemyChoice.Reward();
            player.Gold += reward;
            activeEnemies.Remove(enemyChoice);
            enemyKilled++;
            fightIsOn = false;
            Console.WriteLine($"Gratulacje, pokonałeś {enemyChoice.Name}! Nagroda: {reward} złota\n");

            if (enemyKilled >= howManyEnemies)
            {
                Console.WriteLine("Pokonałeś wszystkich przeciwników, nie masz już z kim walczyć");
                gameIsOn = false;
            }
            else if (!AskContinue())
            {
                gameIsOn = false;
            }
        }
        else
        {
            player.TakeDamage(enemyChoice.MakeDamage());
            if (!player.IsAlive())
            {
                Console.WriteLine("Koniec gry, przegrałeś");
                fightIsOn = false;
                gameIsOn = false;
            }
        }
    }
}

Console.WriteLine("\nKONIEC GRY\n");
Console.WriteLine("=== Podsumowanie ===");
Console.WriteLine($"Zdrowie: {player.Health}/{player.MaxHealth}");
Console.WriteLine($"Złoto: {player.Gold}");
Console.WriteLine($"Liczba pokonanych: {enemyKilled}");

bool AskContinue()
{
    while (true)
    {
        Console.Write("Chcesz dalej kontynuować grę? (T/N): ");
        string answer = Console.ReadLine()!;
        if (answer == "t" || answer == "T") return true;
        if (answer == "n" || answer == "N") return false;
        Console.WriteLine("Wpisz T albo N");
    }
}

int DecisionChoice()
{
    while (true)
    {
        Console.Write("Wybierz decyzje 1-3: ");
        if (int.TryParse(Console.ReadLine()!, out int choice))
        {
            if (choice >= 1 && choice <= 3)
            {
                return choice;
            }
            else
            {
                Console.WriteLine("Podaj liczbę z zakresu 1-3");
            }
        }
        else
        {
            Console.WriteLine("Wybór ma być liczbą nie tekstem");
        }
    }
}

int EnemyChoice()
{
    while (true)
    {
        Console.Write($"Wybierz przeciwnika 1-{activeEnemies.Count}: ");
        if (int.TryParse(Console.ReadLine()!, out int choice))
        {
            if (choice >= 1 && choice <= activeEnemies.Count)
            {
                return choice;
            }
            else
            {
                Console.WriteLine($"Podaj liczbę z zakresu 1-{activeEnemies.Count}");
            }
        }
        else
        {
            Console.WriteLine("Wybór ma być liczbą nie tekstem");
        }
    }
}