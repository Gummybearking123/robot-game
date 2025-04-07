using System.Data;
using System;
using System.Collections;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF
using System.IO;
using System.Linq; // NEEDED FOR REGULAR LISTS
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Godot;

public partial class play_r : CharacterBody2D
{
	string[] allowedColors = { "red", "blue", "green", "yellow", "purple", "orange", "white"};
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f;
	public double mathy;
	public const float CoyoteTime = 0.15f; // 150ms of coyote time
	public bool CanMove = true;
	public bool CanDoAnything = true;

	public float DisplayDurationSeconds { get; set; } = 2.0f;
	private Dictionary<string, object> variables = new Dictionary<string, object>();
	public Vector2 OverheadOffset = new Vector2(0, -50); // Offset above the player


	PlayrText dialogue;

	[Signal]
	public delegate void SpeechEventHandler(string text); // this signal is used when the character speaks to send the dialogue to the dialogue box code
	[Signal]
	public delegate void VariableUpdatedEventHandler(string one, string two); // this signal is used when the value of a variable has been updated.
	[Signal]
	public delegate void ListBotEventHandler(string name);
	[Signal]
	public delegate void ListBotAddBallEventHandler(string name, string colour);

	private GDScript _loadedscript;
	private float _coyoteTimer = 0.0f;
	
	
	public override void _Ready()
	{
		dialogue = GetNode<PlayrText>("PlayrText"); //defines dialoguebox
		dialogue.Visible = false;
		if (!HasSignal(nameof(SpeechEventHandler)))
		{
			AddUserSignal(nameof(SpeechEventHandler)); 
		}
		if (!HasSignal(nameof(VariableUpdatedEventHandler)))
		{
			AddUserSignal(nameof(VariableUpdatedEventHandler));
		}
		if (!HasSignal(nameof(ListBotEventHandler)))
		{
			AddUserSignal(nameof(ListBotEventHandler));
		}
		if (!HasSignal(nameof(ListBotAddBallEventHandler)))
		{
			AddUserSignal(nameof(ListBotAddBallEventHandler));
		}


	}

	public void SetVariable(string key, object value)
	{
		variables[key] = value;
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
		if (Input.IsActionJustPressed("ui_accept") && _coyoteTimer > 0 && CanMove && CanDoAnything)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0; // Disable coyote time after jump
		}

		// Handle movement
		// Handle horizontal movement only if CanMove is true
		if (CanMove && CanDoAnything)
		{
			float direction = Input.GetAxis("ui_left", "ui_right");
			if (direction != 0)
			{
				velocity.X = direction * Speed;
			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			}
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
		// GD.Print("The REAL script is located here: " + realscript); // checking the larger filepath for the script. will be removed in the future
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
			if (trimmedLine.StartsWith("listy")) // checks if player is making a new list
			{
				GD.Print("Sunnuva");
			}
			// Did the user say that they wanted to add sumthin????? Is this a list???
			else if (Regex.IsMatch(trimmedLine, @"(\w+)\.add\((.+)\)")) 
			{
				Match addmatch = Regex.Match(trimmedLine, @"(\w+)\.add\((.+)\)"); // checks for the syntax to add stuff to a list
				if(addmatch.Success)
				{
					string listname = addmatch.Groups[1].Value;
					string valueadded = addmatch.Groups[2].Value.Trim('"'); //removes potential quotes
					if(variables.ContainsKey(listname) && variables[listname] is List<string> list) // checks if this is an actual list
					{
						if(list.Count <= 5){ // makes sure list isn't at capacity
							if(allowedColors.Contains(valueadded)){
								list.Add(valueadded);
								GD.Print($"Added the value {valueadded} to {listname}");
								EmitSignal(nameof(ListBotAddBallEventHandler), listname, valueadded);
							}
							else{
								GD.Print("That is not a colour");
							}	
						}
						else{
							GD.Print("There ain't enough space broski"); //
						}
						
						
					}
					else{
						GD.Print("ERROR!! FIND THIS LIST!!!!");
					}
				}

			}
			// Did the user say that they wanted to remove sumthin????? Can't be a list?? Right?
			else if(Regex.IsMatch(trimmedLine,@"(\w+)\.remove\((.+)\)"))
			{
				Match removematchy = Regex.Match(trimmedLine,@"(\w+)\.remove\((.+)\)");
				if(removematchy.Success)
				{
					// this makes the first part of the user input the lists name
					string nameoflist = removematchy.Groups[1].Value;
					string valuename = removematchy.Groups[2].Value.Trim('"');
					if(variables.ContainsKey(nameoflist) && variables[nameoflist] is List<string> list) // checks if this is an actual list
					{
						if (list.Remove(valuename))
						{
							GD.Print($"Removed {valuename} from {nameoflist}");
							EmitSignal(nameof(ListBotEventHandler), nameoflist);
						}
						else{
							GD.Print($"Stoopid!!! Ain't no value named {valuename} in {nameoflist}!!!!!!!");
						}
					}
					else{
						GD.Print("ERRORR!!!! WE CAN'T FIND THE LIST!!!!");
					}
				}

			}
			else if(trimmedLine.StartsWith("var"))
			{
				Match varMatch = Regex.Match(trimmedLine,@"var\s+(\w+)\s*=\s*(.+)");
				if (varMatch.Success) // if it finds the rest of the syntax after var
				{
					string varName = varMatch.Groups[1].Value; // locates the variable name
					string value = varMatch.Groups[2].Value; // locates the value the user inputted

					if (variables.ContainsKey(varName)) // Making sure the variable exists
					{
						object assignedValue = ParseValue(value);
						variables[varName] = assignedValue;
						EmitSignal(nameof(VariableUpdatedEventHandler), varName, value);
						GD.Print($"Variable {varName} updated to: {assignedValue}");
					}
					else
					{
						GD.Print($"Error: Variable {varName} not found.");
					}
				}
				else
				{
					GD.Print("Invalid variable assignment syntax.");
				}
			}
			else if (trimmedLine.StartsWith("print"))
			{
				/*below Regex is used. It stands for regular expression used to match patterns in text
				this kind of functionality is vitally important to the project as it allows the PLAY-R
				script to easily identify keywords of this 'psuedocode esque language that will be used
				in this project*/

				// Here Regex is looking for a print function that matches the description below which includes brackets and quotes
				Match match = Regex.Match(trimmedLine,@"print\((.+?)\)");
				if (match.Success){ // In this case, it was able to match its target within the text
					string text = match.Groups[1].Value; //This should remove the actual text from the print function and save it as a string
					ReviewSpeak(text); // runs the speak method
				}

			}

		}
	}

	private void ReviewSpeak(string speak){
		//checks if the dictionary variables contains the stuf you inputted in the print statement
		if(variables.ContainsKey(speak))
		{
			// outputs the value assign to the defined variable
			Speak(variables[speak].ToString());
		}
		// if the value the user inputted after print was an integer
		else if(int.TryParse(speak, out int result)){
			Speak(result.ToString());
		}
		// checks if there's any math involved
		else if (speak.Contains("+") || speak.Contains("-") || speak.Contains("*") || speak.Contains("/") && !speak.Contains('"')){
			try{
				mathy = EvaluateExpression(speak);
				GD.Print($"PLAY-R CALCULATES : {speak}");
				Speak(mathy.ToString());

			}
			catch{
				GD.Print("ERROR WITH MATH!!!!");
			}
		}
		else{
			Speak(speak.Trim('"')); //removes the string quotation marks
		}
	}

	static double EvaluateExpression(string expression)
	{
		DataTable table = new DataTable(); // Does Mathy stuff
		return Convert.ToDouble(table.Compute(expression, "")); // Useful for math
	}

	public void Speak(string text){ // takses the text it will be saying as input
		GD.Print($"PLAY-R SAYS: {text}"); // prints out the text parameter to Godot's console
		EmitSignal(nameof(SpeechEventHandler), text); // sends the inputted text to the environment script, which should send this to the dialogue box script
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

	private object ParseValue(string value)
	{
		// Try parsing as integer
		if (int.TryParse(value, out int intResult))
		{
			return intResult;
		}
		// Try parsing as float
		else if (float.TryParse(value, out float floatResult))
		{
			return floatResult;
		}
		// Check for math expressions
		else if (value.Contains("+") || value.Contains("-") || value.Contains("*") || value.Contains("/"))
		{
			try
			{
				return EvaluateExpression(value);
			}
			catch
			{
				GD.Print("ERROR WITH MATH!!!!");
				return null;
			}
		}
		// Otherwise, treat it as a string and remove quotation marks
		return value.Trim('"');
	}
}
