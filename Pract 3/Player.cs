using System;
using System.Collections.Generic;

public class Player(string nickname)
{
    private readonly Inventory _inventory = new Inventory(20);

    public IWeapon Weapon { get; set; }
    
    public string Nickname { get; private set; } = nickname;

    public double HealthPoints { get; private set; } = 100.0;

    public int Level { get; private set; } = 1;

    public override string ToString()
    {
        return $"Player: {Nickname} | Level: {Level.ToString()}";
    }


    public double DoDmg(double x, double y)
    {
        return Weapon is null ? 0.0 : Weapon.DoDamge(x, y);
    }
}
