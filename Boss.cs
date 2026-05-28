using System;

namespace Komplettering;

public class Boss : Enemy 
{
 public int Phase { get; set; }

    public Boss(string name, int health, int attack, int defense, Weapon weapon, int difficulty)
        : base(name, health, attack, defense, weapon, difficulty)
    {
        Phase = 1;
    }

    // Boss blir starkare när HP är lågt
    public void CheckPhase()
    {
        if (Health <= 50 && Phase == 1)
        {
            Phase = 2;
            Attack += 10;

            Console.WriteLine($"{Name} går in i phase 2!");
        }
    }
}
