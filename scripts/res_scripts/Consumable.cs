using Godot;
using System;

[GlobalClass]
public partial class Consumable : Item
{
    [Export]
    public int AmountHealth = 0;
    [Export]
    public int AmountMana = 0;
}
