Random roll = new Random();

int playerHp = 10;
int monsterHp = 10;

while (playerHp > 0 && monsterHp > 0)
{
    int attack = roll.Next(1, 11);
    monsterHp -= attack;
    Console.WriteLine($"Monster was damaged and lost {attack} health and now has {monsterHp} health.");
    
    if (monsterHp < 0) continue;

    attack = roll.Next(1, 11);
    playerHp -= attack;
    Console.WriteLine($"Hero was damaged and lost {attack} health and now has {playerHp} health.");
}

Console.WriteLine(playerHp > monsterHp ? "Hero wins!" : "Monster wins!");