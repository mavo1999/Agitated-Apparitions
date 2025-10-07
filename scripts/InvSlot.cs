using Godot;
using System;

public partial class InvSlot : Button
{
	[Export]
	public Item item;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//item = (Item)ResourceLoader.Load("res://resources/items/baton.tres");
		Text = item.Name;
	}



	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
