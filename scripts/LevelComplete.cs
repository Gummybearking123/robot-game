using System.Threading.Tasks.Dataflow;
using Godot;
using System;

public partial class LevelComplete : Control
{
	[Export] TextureButton retry;
	[Export] TextureButton nextlevel;
	[Export] TextureButton levelselect;
	public string level = null;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		retry.Pressed += OnRetryButtonPressed;
		nextlevel.Pressed += OnNextLevelPressed;
		levelselect.Pressed += OnLevelSelectPressed;
	}

	private void OnRetryButtonPressed(){
		GD.Print("The RETRY button was pressed");
		GetTree().ChangeSceneToFile($"res://scenes/Big Boy Scenes/level_{level}.tscn");
	}

	private void OnNextLevelPressed()
	{
		GD.Print($"The Next Level button was pressed on level: {level}");
		if (!string.IsNullOrEmpty(level))
		{
			//Splits the level name where it says _
			string[] parts = level.Split('_');
			// checks that the number gained is an actual number
			if (parts.Length == 2 && int.TryParse(parts[0], out int levelGroup) && int.TryParse(parts[1], out int levelNumber))
			{
				// increase the int of the number so that next level can be loaded
				int nextLevelNumber = levelNumber + 1;
				// creates a string that will have the next level to be loaded
				string theactualnextlevel = $"res://scenes/Big Boy Scenes/level_{levelGroup}_{nextLevelNumber}.tscn";

				// Check if the next level file exists before trying to load it
				if (ResourceLoader.Exists(theactualnextlevel))
				{
					GetTree().ChangeSceneToFile(theactualnextlevel);
				}
				else
				{
					if(level == "1_3")
					{
						GetTree().ChangeSceneToFile($"res://scenes/Big Boy Scenes/level_2_1.tscn");
					}
					else if(level == "2_3"){
						GetTree().ChangeSceneToFile($"res://scenes/Big Boy Scenes/level_3_1.tscn");
					}
					else{
						// Debug error
						GD.Print($"Next level not found: {theactualnextlevel}");
					}


				}
			}
			else
			{
				// Debug error
				GD.PushWarning($"Invalid level format: {level}. Cannot determine next level.");
			}
		}
		else
		{
			GD.PushWarning("Current level is not set. Cannot load next level.");
		}
	}

	private void OnLevelSelectPressed(){
		GD.Print("The Level Select Button was pressed");
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_selection.tscn");
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
