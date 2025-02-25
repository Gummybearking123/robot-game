using Godot;
using System;

public partial class CanvasLayer : Godot.CanvasLayer
{
	private TextureButton codemode;
	private TextEdit codeEditor;
	private TextureButton runbutton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	codemode = GetNode<TextureButton>("CodeModeButton");

	if (codemode == null)
	{
		GD.Print("Error: CodeModeButton not found!");
	}
	else
	{
		GD.Print("Success: CodeModeButton found!");
		codemode.Visible = true; // Make it visible
	}
		codeEditor = GetNode<TextEdit>("CanvasLayer/CodeEditor");
		runbutton = GetNode<TextureButton>("CanvasLayer/RunButton");
		// We do not want the code editor and the run button to be visible by default
		codeEditor.Visible = false;
		runbutton.Visible = false;
	}	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
