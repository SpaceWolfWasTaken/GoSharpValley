using Godot;
using System.Collections.Generic;

public class Upgradable(string name, Dictionary<Enums.ItemEnum, int> cost, string icon)
{
    public string Name { get; set; } = name;
    public Dictionary<Enums.ItemEnum, int> Cost { get; set; } = cost;
    public Texture2D Icon { get; set; } = GD.Load<Texture2D>("res://graphics/icons/" + icon);
}
