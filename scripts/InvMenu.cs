using Godot;
using System;

public partial class InvMenu : Control
{
	bool menuEntered = false;
	GameManager gm;
	VBoxContainer invSlotCont1;
	VBoxContainer invSlotCont2;
	Player player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		gm = (GameManager)GetTree().GetFirstNodeInGroup("GameManager");
		invSlotCont1 = GetNode<VBoxContainer>("PanelContainer/MarginContainer/Items/InvSlotContainer1");
		invSlotCont2 = GetNode<VBoxContainer>("PanelContainer/MarginContainer/Items/InvSlotContainer2");
		player = (Player)GetTree().GetFirstNodeInGroup("Player");
		GD.Print("Current inventory:");
		foreach (Item item in player.inventory.items)
		{
			GD.Print(item.Name);
		}

		int i = 0;
		foreach (Node child in invSlotCont1.GetChildren())
		{
			if (child is InvSlot slot)
			{
				if (i < player.inventory.items.Count)
				{
					slot.item = player.inventory.items[i];
					slot.Text = slot.item.Name;
					slot.ButtonDown += () => ShowContextMenu(slot.item,i);
					i++;
				}
			}
		}
		foreach (Node child in invSlotCont2.GetChildren())
		{
			if (child is InvSlot slot)
			{
				if (i < player.inventory.items.Count)
				{
					slot.item = player.inventory.items[i];
					slot.Text = slot.item.Name;
					slot.ButtonDown += () => ShowContextMenu(slot.item,i);
					i++;
				}
			}
		}
		GetNode<InvSlot>("PanelContainer/MarginContainer/Items/InvSlotContainer1/ItemSlot0").GrabFocus();
	}

	public void ShowContextMenu(Item item, int slotNum)
	{
		PackedScene scene = ResourceLoader.Load<PackedScene>("res://scenes/menus/ItemContextMenu.tscn");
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
		else {
			menuEntered = true;
		}

	}
}
