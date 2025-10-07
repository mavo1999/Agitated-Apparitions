using Godot;
using System;

[GlobalClass]
public partial class Clothing : Item
{
    [Export] public int BonusDefense = 0;
    [Export] public int BonusMaxHP = 0;
    [Export] public int BonusMaxMP = 0;
}
