using System;

namespace Komplettering;


public class Fighter
{
    public string Name { get; set; }

    public int Health { get; set; }

    public int Attack { get; set; }

    public int Defense { get; set; }

    // Komposition: Fighter har ett weapon
    public Weapon MainWeapon { get; set; }

    public Fighter(string name, int health, int attack, int defense, Weapon weapon)
    {
        Name = name;
        Health = health;
        Attack = attack;
        Defense = defense;

        MainWeapon = weapon;
    }

    // Metod för attack
    public void AttackEnemy(Fighter enemy)
    {
        int damage = Attack + MainWeapon.Damage - enemy.Defense;

        if (damage < 0)
        {
            damage = 0;
        }

        enemy.Health -= damage;

        Console.WriteLine($"{Name} attackerar {enemy.Name} med {MainWeapon.Name}");
    }
} 