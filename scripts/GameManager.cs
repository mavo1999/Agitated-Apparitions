using Godot;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

[GlobalClass]
public partial class GameManager : Node
{
    public Node2D CurrentRoom;
    public Node2D PlayerContainer;
    public CanvasLayer Menu;

    const string roomPath = "res://scenes/rooms/";
    const string entityPath = "res://scenes/entities/";
    const string menuPath = "res://scenes/menus/";
    string fullPath;
    public override async void _Ready()
    {
        CurrentRoom = (Node2D)GetTree().GetFirstNodeInGroup("CurrentRoom");
        PlayerContainer = (Node2D)GetTree().GetFirstNodeInGroup("PlayerContainer");
        Menu = (CanvasLayer)GetTree().GetFirstNodeInGroup("Menu");
        await LoadScene(PlayerContainer, "Player");
        await LoadScene(CurrentRoom, "Room1");
        Player player = (Player)PlayerContainer.GetChild(0);
        Node2D spawnPoint = (Node2D)GetTree().GetFirstNodeInGroup("SpawnPoint");
        player.setPosition(spawnPoint.Position);
    }

    public static void NextRoom(string roomName)
    {

    }

    public async void Resume()
    {
        foreach (Node child in Menu.GetChildren())
        {
            child.QueueFree();
            await ToSignal(child, "tree_exited");
        }
        GetTree().Paused = false;
    }

    public async void FieldMenu()
    {
/*         if (GetTree().Paused == false)
        {
            GetTree().Paused = true;
        } */
        await LoadScene(Menu, "FieldMenu");
    }

    public async Task LoadScene(Node mainSubNode, string sceneName)
    {
        fullPath = "";

        if (mainSubNode.IsInGroup("CurrentRoom"))
        {
            fullPath += roomPath;
        }
        else if (mainSubNode.IsInGroup("Menu"))
        {
            fullPath = menuPath;
        }
        else if (mainSubNode.IsInGroup("PlayerContainer"))
        {
            fullPath = entityPath;
        }
        fullPath += sceneName + ".tscn";

        PackedScene scene = (PackedScene)ResourceLoader.Load(fullPath);

        if (scene == null)
        {
            GD.PrintErr("Scene not found!");
            return;
        }

        foreach (Node child in mainSubNode.GetChildren())
        {
            child.QueueFree();
            await ToSignal(child, "tree_exited");
        }

        Node instance = scene.Instantiate();

        mainSubNode.AddChild(instance);

    }

}
