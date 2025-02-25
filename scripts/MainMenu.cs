using Godot;

public partial class MainMenu : Control
{
	public override void _Ready()
	{
		GetNode<TextureButton>("VBoxContainer/PlayButton").Pressed += OnPlayButtonPressed;
		GetNode<TextureButton>("VBoxContainer/QuitButton").Pressed += OnQuitButtonPressed;
	}

	private void OnPlayButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/level_selection.tscn");
	}

	private void OnQuitButtonPressed()
	{
		GetTree().Quit();
	}
}
