namespace W10;

public class Unit
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int Level { get; set; }
    public float Health { get; set; }
    public int Gold { get; set; }
    public string UnitEffect { get; set; }
    public bool IsActive { get; set; }

    public Unit() { }

    public Unit(string name, string role, int level, float health, int gold, string unitEffect, bool isActive = true)
    {
        Name = name;
        Role = role;
        Level = level;
        Health = health;
        Gold = gold;
        UnitEffect = unitEffect;
        IsActive = isActive;
    }
}
