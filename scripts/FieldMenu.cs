using Godot;
using System;

public partial class FieldMenu : Control
{
	Button ItemsBtn;
	Button StatsBtn;
	Button SaveBtn;
	Button ExitBtn;

	GameManager gm;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		gm = (GameManager)GetTree().GetFirstNodeInGroup("GameManager");

		StatsBtn = GetNode<Button>("MainPanel/VBoxContainer/StatsBtn");
		ItemsBtn = GetNode<Button>("MainPanel/VBoxContainer/ItemsBtn");
		SaveBtn = GetNode<Button>("MainPanel/VBoxContainer/SaveBtn");
		ExitBtn = GetNode<Button>("MainPanel/VBoxContainer/ExitBtn");

		StatsBtn.ButtonDown += CallStatsMenu;
		ItemsBtn.ButtonDown += CallInventory;
		SaveBtn.ButtonDown += ExitMenu;
		ExitBtn.ButtonDown += ExitMenu;

		StatsBtn.GrabFocus();

	}

	public async void CallStatsMenu()
	{
		await gm.LoadScene(gm.Menu, "StatsMenu");
	}
	public async void CallInventory()
	{
		await gm.LoadScene(gm.Menu, "InvMenu");
	}
	public void CallSaveSelection()
	{

	}

	public void ExitMenu()
	{
		gm.Resume();
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("call_menu") && GetTree().Paused == true)
		{
			gm.Resume();
		}
		else
		{
			GetTree().Paused = true;
		}
		
    }

}
