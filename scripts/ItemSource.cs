using Godot;
using System;

public partial class ItemSource : Area2D
{
	[Export]
	public Item item;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//item = ResourceLoader.Load<Item>("res://resources/items/bread.tres");
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.

	public void OnBodyEntered(Node2D body)
	{
		if (item != null && body is Player player)
		{
			bool itemPickedUp = player.pickUpItem(item);
			item = (itemPickedUp == true) ? null : item;
		}
		else
		{
			GD.Print("This spot doesn't have anything to hide...");
		}
	}
}