using System;

namespace Komplettering;

class Program {


 static void Main()
    {
// Skapar vapen
        Weapon sword = new Weapon("Sword", 5);

        // Skapar fighter
        Fighter hero = new Fighter("Hero", 100, 20, 10, sword);

        // Generisk lista med fighters
        List<Fighter> fighters = new List<Fighter>();
        fighters.Add(hero);

        // Generisk lista med weapons
        List<Weapon> weapons = new List<Weapon>();
        weapons.Add(sword);

        // Skriver ut fighters
        foreach (Fighter f in fighters)
        {
            Console.WriteLine($"Fighter: {f.Name}");
        }

        // Skriver ut weapons
        foreach (Weapon w in weapons)
        {
            Console.WriteLine($"Weapon: {w.Name}");
        }

        // Visar fighterns vapen
        Console.WriteLine($"{hero.Name} använder {hero.MainWeapon.Name}");

        Console.WriteLine("Tryck ENTER för att avsluta...");
        Console.ReadLine();
    } 
    
}