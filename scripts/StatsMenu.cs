using Godot;
using System;

public partial class StatsMenu : Control
{
	bool menuEntered = false;
	GameManager gm;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		gm = (GameManager)GetTree().GetFirstNodeInGroup("GameManager");
		GetNode<PanelContainer>("PanelContainer").GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("call_menu") && menuEntered == true)
		{
			gm.Resume();
		}
		else if (Input.IsActionJustPressed("cancel") && menuEntered == true)
		{
			gm.FieldMenu();
		}
		else
		{
			menuEntered = true;
		}
	}

}
