using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 75.0f;
	public AnimationTree animationTree;
	public AnimationNodeStateMachinePlayback playback;

	[Export]
	public Inventory inventory;
	public const int maxInventorySize = 14;

	public GameManager gm;

	public override void _Ready()
	{
		gm = (GameManager)GetTree().GetFirstNodeInGroup("GameManager");
		animationTree = GetNode<AnimationTree>("AnimationTree");
		playback = animationTree.Get("parameters/playback").As<AnimationNodeStateMachinePlayback>();
		inventory = (Inventory)ResourceLoader.Load("res://resources/save_data/current_inventory.tres");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		if (Input.IsActionJustPressed("call_menu"))
		{
			gm.FieldMenu();
		}
		if (Input.IsActionJustPressed("check"))
		{
			GetNode<AnimationPlayer>("AnimationPlayer").Play("check");
		}
		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("move_west", "move_east", "move_north", "move_south");

		HandleAnimation(direction);

		velocity = direction * Speed;

		Velocity = velocity;
		MoveAndSlide();
	}

	public void HandleAnimation(Vector2 direction)
	{
		if (direction == Vector2.Zero)
		{
			playback.Travel("Idle");
		}
		else
		{
			playback.Travel("Walk");
			animationTree.Set("parameters/Walk/BlendSpace2D/blend_position", direction);
			animationTree.Set("parameters/Idle/BlendSpace2D/blend_position", direction);
		}
	}

	public void setPosition(Vector2 newPosition)
	{
		Position = newPosition * Scale;
		GD.Print("Player has been spawned! Position X :" + Position.X + "\nPosition Y: " + Position.Y);

	}

	public bool pickUpItem(Item item)
	{
			GD.Print("You found a " + item.Name + ".");
		if (inventory.items.Count < maxInventorySize)
		{
			inventory.items.Add(item);
			GD.Print("Stowed the item safely.");
			return true;
		}
		else
		{
			GD.Print("Whoops, can't carry any more stuff, might as well make some space in your bag, eh?");
			return false;
		}
	}
}
