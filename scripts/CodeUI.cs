using System.Threading.Tasks.Dataflow;
using System.IO;
using Godot;
using System;

public partial class CodeUI : Godot.CanvasLayer
{
	private TextureButton codemode;
	private CodeEdit codeEditor;
	private TextureButton runbutton;
	private FileDialog savefile;
		[Signal]
	public delegate void RunnySignalEventHandler(string message);
	private string filePath = "res://scripts/output.txt";


	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!HasSignal(nameof(RunnySignalEventHandler)))
		{
			AddUserSignal(nameof(RunnySignalEventHandler));
		}
		codemode = GetNode<TextureButton>("CodeModeButton");
		if (codemode == null)
		{
			GD.Print("Error: CodeModeButton not found!");
		}
		else
		{
			GD.Print("Success: CodeModeButton found!");
			codemode.Visible = true; // Make it visible
			codemode.Pressed += CodeModeButtonPressed;
		}
			codeEditor = GetNode<CodeEdit>("CodeEditor");
			runbutton = GetNode<TextureButton>("RunButton");
			savefile = GetNode<FileDialog>("SaveFileDialog");
			// We do not want the code editor and the run button to be visible by default
			codeEditor.Visible = false;
			runbutton.Visible = false;
			runbutton.Pressed += RunButtonPressed;
	}	
	private void CodeModeButtonPressed()
	{
		codeEditor.Visible = true;
		runbutton.Visible = true;
	}
	private void RunButtonPressed()
	{
		string code = codeEditor.Text;
		using (StreamWriter writer = new StreamWriter(ProjectSettings.GlobalizePath(filePath))){
			writer.Write(code);
		}
		GD.Print("Code saved to " + filePath); //Save to file path
		EmitSignal(nameof(RunnySignalEventHandler), "Hello, Parent!");
		// Emit signal to notify other scripts (like player)

		

	}
	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

}
