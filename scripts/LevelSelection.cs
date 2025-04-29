using Godot;
using System;

public partial class LevelSelection : Control
{
	[Export] TextureButton level1_1;
	[Export] TextureButton level1_2;
	[Export] TextureButton level1_3;
	[Export] TextureButton level2_1;
	[Export] TextureButton level2_2;
	[Export] TextureButton level2_3;
	[Export] TextureButton level3_1;
	[Export] TextureButton level3_2;
	[Export] TextureButton level3_3;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (level1_1 != null)
		{
			level1_1.Pressed += OnLevel1_1ButtonPressed;
		}
		if (level1_2 != null)
		{
			level1_2.Pressed += OnLevel1_2ButtonPressed;
		}
		if (level1_3 != null)
		{
			level1_3.Pressed += OnLevel1_3ButtonPressed;
		}
		if (level2_1 != null)
		{
			level2_1.Pressed += OnLevel2_1ButtonPressed;
		}
		if (level2_2 != null)
		{
			level2_2.Pressed += OnLevel2_2ButtonPressed;
		}
		if (level2_3 != null)
		{
			level2_3.Pressed += OnLevel2_3ButtonPressed;
		}
		if (level3_1 != null)
		{
			level3_1.Pressed += OnLevel3_1ButtonPressed;
		}
		if (level3_2 != null)
		{
			level3_2.Pressed += OnLevel3_2ButtonPressed;
		}
		if (level3_3 != null)
		{
			level3_3.Pressed += OnLevel3_3ButtonPressed;
		}
		GetNode<Button>("VBoxContainer/Level1").Pressed += OnLevelOneButtonPressed;
		GetNode<Button>("VBoxContainer/Level2").Pressed += OnLevelTwoButtonPressed;
		GetNode<Button>("VBoxContainer/Playground").Pressed += OnPlaygroundButtonPressed;
	}
		public void OnLevel1_1ButtonPressed()
	{
		GD.Print("Level 1-1 Button Pressed!");
		// Code that handles if the player presses the button of level 1-1 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_1_1.tscn");
	}

	public void OnLevel1_2ButtonPressed()
	{
		GD.Print("Level 1-2 Button Pressed!");
		// Code that handles if the player presses the button of level 1-2 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_1_2.tscn");
	}	

	public void OnLevel1_3ButtonPressed()
	{
		GD.Print("Level 1-3 Button Pressed!");
		// Code that handles if the player presses the button of level 1-3 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_1_3.tscn");
	}

	public void OnLevel2_1ButtonPressed()
	{
		GD.Print("Level 2-1 Button Pressed!");
		// Code that handles if the player presses the button of level 2-1 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_2_1.tscn");
	}

	public void OnLevel2_2ButtonPressed()
	{
		GD.Print("Level 2-2 Button Pressed!");
		// Code that handles if the player presses the button of level 2-2 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_2_2.tscn");

	}

	public void OnLevel2_3ButtonPressed()
	{
		GD.Print("Level 2-3 Button Pressed!");
		// Code that handles if the player presses the button of level 2-3 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_2_3.tscn");
	}

	public void OnLevel3_1ButtonPressed()
	{
		GD.Print("Level 3-1 Button Pressed!");
		// Code that handles if the player presses the button of level 3-1 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_3_1.tscn");
	}

	public void OnLevel3_2ButtonPressed()
	{
		GD.Print("Level 3-2 Button Pressed!");
		// Code that handles if the player presses the button of level 3-2 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_3_2.tscn");
	}

	public void OnLevel3_3ButtonPressed()
	{
		GD.Print("Level 3-3 Button Pressed!");
		// Code that handles if the player presses the button of level 3-3 here
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_3_3.tscn");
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
