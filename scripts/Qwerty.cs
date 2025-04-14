using Godot;
using System;

public partial class Qwerty : Node2D
{
	// Called when the node enters the scene tree for the first time.
	QwertyText qwertyText;
	public override void _Ready()
	{
		qwertyText = GetNode<QwertyText>("QwertyText");
		qwertyText.Visible = false;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Tutorial(){
		qwertyText.Visible = true;
		qwertyText.ReadTutorial();

	}

	public void ContTutorial(){
		qwertyText.ContinueTutorial();
	}

	public void BoolTutorial(){
		qwertyText.Visible = true;
		qwertyText.BoolLessonStart();
	}
}
