using System;

namespace Komplettering;

public class Enemy : Fighter 
{

    public int Difficulty { get; set; }

    public Enemy(string name, int health, int attack, int defense, Weapon weapon, int difficulty)
        : base(name, health, attack, defense, weapon)
    {
        Difficulty = difficulty;
    }
}

