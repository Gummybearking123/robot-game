using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Godot;

public partial class play_r : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f; 
	public const float CoyoteTime = 0.15f; // 150ms of coyote time

	public float DisplayDurationSeconds { get; set; } = 2.0f;
	public Vector2 OverheadOffset = new Vector2(0, -50); // Offset above the player


	DialogueBox dialogue;

	[Signal]
	public delegate void SpeechEventHandler(string text); // this signal is used when the character speaks to send the dialogue to the dialogue box code
	private GDScript _loadedscript;
	private float _coyoteTimer = 0.0f;
	
	
	public override void _Ready()
	{
		dialogue = GetNode<DialogueBox>("DialogueBox"); //defines dialoguebox
		dialogue.Visible = false;
		if (!HasSignal(nameof(SpeechEventHandler)))
		{
			AddUserSignal(nameof(SpeechEventHandler)); 
		}


	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Apply gravity
		if (!IsOnFloor())
		{
			_coyoteTimer -= (float)delta; // Countdown coyote time
			velocity.Y += Gravity * (float)delta;
		}
		else
		{
			_coyoteTimer = CoyoteTime; // Reset coyote time when on the floor
		}

		// Handle jump with coyote time
		if (Input.IsActionJustPressed("ui_accept") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0; // Disable coyote time after jump
		}

		// Handle movement
		float direction = Input.GetAxis("ui_left", "ui_right");
		if (direction != 0)
		{
			velocity.X = direction * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			
		}

		Velocity = velocity;
		MoveAndSlide();


	}

	// WARNING: EVERY LINE OF CODE BELOW IS ALL ABOUT THE ROBOT'S ABILITY TO HAVE ITS CODE EDITED FROM WITHIN THE GAME!!!!!!! 
	// TURN BACK NOW!!!!!

	public void RunScript() // runs the method known as runscript
	{
		GD.Print("RunScript() called in PLAY-R!");
		string savedScript = "res://scripts/output.txt"; // saves the script of the player's input as a string
		string realscript = ProjectSettings.GlobalizePath(savedScript);
		GD.Print("The REAL script is located here: " + realscript); // checking the larger filepath for the script. will be removed in the future
		if(!File.Exists(realscript)){
			GD.Print("PLAY-R cannot find saved script: " + realscript);
			return;
		}
		 // the aim of fileaccess in this case is the read the output file.
		Godot.FileAccess file = Godot.FileAccess.Open(realscript,Godot.FileAccess.ModeFlags.Read); 
		if(file == null){ // check if the script actually exists
			GD.Print("PLAY-R FAILED TO LOAD SCRIPT"); // it doesn't exist
			return; // return to monke
		}
		// the blueprint is the file read as text
		string blueprint = file.GetAsText();
		file.Close(); // dont need you no more. so you can close the

		GD.Print("PLAY-R File Contents: " + blueprint);
		ProcessTextContent(blueprint); // runs a new method
	}

	public void ProcessTextContent(string content){
		string[] lines = content.Split("\n");
		foreach(string line in lines){
			string trimmedLine = line.Trim(); // removes whitespace (the weird empty spaces you see in text)
			if (trimmedLine.StartsWith("print"))
			{
				/*below Regex is used. It stands for regular expression used to match patterns in text
				this kind of functionality is vitally important to the project as it allows the PLAY-R
				script to easily identify keywords of this 'psuedocode esque language that will be used
				in this project*/

				// Here Regex is looking for a print function that matches the description below which includes brackets and quotes
				Match match = Regex.Match(trimmedLine,@"print\(""(.+?)""\)");
				if (match.Success){ // In this case, it was able to match its target within the text
					string text = match.Groups[1].Value; //This should remove the actual text from the print function and save it as a string
					Speak(text); // runs the speak method
				}

			}

		}
	}

	public void Speak(string text){ // takses the text it will be saying as input
		GD.Print($"PLAY-R SAYS: {text}"); // prints out the text parameter to Godot's console
		EmitSignal(nameof(SpeechEventHandler), text); // sends the inputted text to the environment script, which should send this to the dialogue box script
		dialogue.SetGlobalPosition(GlobalPosition + OverheadOffset);
		dialogue.Visible = true;
		_ = HideOverheadMessageAfterDelay();
	}
	private async Task HideOverheadMessageAfterDelay()
	{
		await Task.Delay((int)(DisplayDurationSeconds * 1000));
		if (dialogue != null)
		{
			dialogue.Visible = false;
		}
	}
}
