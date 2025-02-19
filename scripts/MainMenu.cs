using Godot;

public partial class MainMenu : Control
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/PlayButton").Pressed += OnPlayButtonPressed;
		GetNode<Button>("VBoxContainer/QuitButton").Pressed += OnQuitButtonPressed;
	}

	private void OnPlayButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/Big Boy Scenes/playground.tscn");
	}

	private void OnQuitButtonPressed()
	{
		GetTree().Quit();
	}
}
