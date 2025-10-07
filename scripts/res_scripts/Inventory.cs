using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class Inventory : Resource
{

	[Export]
	public Array<Item> items = new Array<Item>();

}
