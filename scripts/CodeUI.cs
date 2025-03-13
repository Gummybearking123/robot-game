using System.Net.Mime;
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
	private TextureButton exit;
	private TextureButton blueprint;
		[Signal]
	public delegate void RunnySignalEventHandler(string message);
		[Signal]
	public delegate void PlayerMoveEventHandler(bool canTheyMove);
	public bool PlayerCanCode = true;
	private string filePath = "res://scripts/output.txt";


	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (!HasSignal(nameof(RunnySignalEventHandler)))
		{
			AddUserSignal(nameof(RunnySignalEventHandler));
		}
		if (!HasSignal(nameof(PlayerMoveEventHandler)))
		{
			AddUserSignal(nameof(PlayerMoveEventHandler));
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
			exit = GetNode<TextureButton>("ExitButton");
			blueprint = GetNode<TextureButton>("BlueprintButton");
			// We do not want the code editor and the run button to be visible by default
			codeEditor.Visible = false;
			runbutton.Visible = false;
			exit.Visible = false;
			blueprint.Visible = false;
			runbutton.Pressed += RunButtonPressed;
			exit.Pressed += ExitButtonPressed;
	}	
	private void CodeModeButtonPressed()
	{
		if(PlayerCanCode){
			codeEditor.Visible = true;
			runbutton.Visible = true;
			exit.Visible = true;
			blueprint.Visible = true;
			//player can't move while ya code now can they?
			EmitSignal(nameof(PlayerMoveEventHandler), false); 
		}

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
	
	private void ExitButtonPressed()
	{
		codeEditor.Visible = false;
		runbutton.Visible = false;
		exit.Visible = false;
		blueprint.Visible = false;
		//player can move now that the code is done now!
		EmitSignal(nameof(PlayerMoveEventHandler), true);
	}
	
	public void CanThePlayerCode(bool canthey)
	{
		PlayerCanCode = canthey; // Update the PlayerCanCode variable
		GD.Print($"PlayerCanCode set to: {PlayerCanCode}"); // Optional: Add a print statement for debugging
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

}
