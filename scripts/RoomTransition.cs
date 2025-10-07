using Godot;
using System;
using System.Threading.Tasks;

public partial class RoomTransition : Area2D
{
	[Export]
	public Vector2 newLocation;

	[Export]
	public string DestinationName = "";

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private async void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			GameManager gm = (GameManager)GetTree().GetFirstNodeInGroup("GameManager");
			await gm.LoadScene(gm.CurrentRoom, DestinationName);
			player.setPosition(newLocation);
		}
	}
}
