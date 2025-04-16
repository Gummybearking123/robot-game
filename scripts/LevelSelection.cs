using Godot;
using System;

public partial class LevelSelection : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/Level1").Pressed += OnLevelOneButtonPressed;
		GetNode<Button>("VBoxContainer/Level2").Pressed += OnLevelTwoButtonPressed;
		GetNode<Button>("VBoxContainer/Playground").Pressed += OnPlaygroundButtonPressed;
	}

	private void OnPlaygroundButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/playground.tscn");
	}

	private void OnLevelOneButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/tutorial.tscn");
	}
	private void OnLevelTwoButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_two.tscn");
	}
}
