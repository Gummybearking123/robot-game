using System.Threading;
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
	bool isCrouching = false;



	string[] allowedColors = { "red", "blue", "green", "yellow", "purple", "pink", "orange", "white", "black"};
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f;
	public double mathy;
	public const float CoyoteTime = 0.15f; // 150ms of coyote time
	public bool CanMove = true;

	public bool IsAnError = false; //checks if there is an error message appearing
	public bool CanDoAnything = true;
	public CancellationTokenSource canceldamessage = new CancellationTokenSource();

	public float DisplayDurationSeconds { get; set; } = 2.0f;
	private Dictionary<string, object> variables = new Dictionary<string, object>();
	public Vector2 OverheadOffset = new Vector2(0, -50); // Offset above the player


	PlayrText dialogue;
	ErrorText failure;

	[Signal]
	public delegate void SpeechEventHandler(string text); // this signal is used when the character speaks to send the dialogue to the dialogue box code
	[Signal]
	public delegate void ErrorEventHandler(string text); //  this signal is used when the character speaks to send the dialogue to the dialogue box code
	[Signal]
	public delegate void VariableUpdatedEventHandler(string one, string two); // this signal is used when the value of a variable has been updated.
	[Signal]
	public delegate void ListBotEventHandler(string name);
	[Signal]
	public delegate void ListBotAddBallEventHandler(string name, string colour);
	[Signal]
	public delegate void ListBotRemoveBallEventHandler(string name, string colour);
	[Signal]
	public delegate void BoolChangeEventHandler(string letter, bool newbool);

	private GDScript _loadedscript;
	private float _coyoteTimer = 0.0f;
	
	
	public override void _Ready()
	{
		dialogue = GetNode<PlayrText>("PlayrText"); //defines dialoguebox
		failure = GetNode<ErrorText>("ErrorText"); //defines errortext
		dialogue.Visible = false;
		failure.Visible = false;
		AddUserSignal(nameof(BoolChangeEventHandler));
		if (!HasSignal(nameof(SpeechEventHandler)))
		{
			AddUserSignal(nameof(SpeechEventHandler)); 
		}
		if (!HasSignal(nameof(ErrorEventHandler)))
		{
			AddUserSignal(nameof(ErrorEventHandler)); 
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
		if (!HasSignal(nameof(ListBotRemoveBallEventHandler)))
		{
			AddUserSignal(nameof(ListBotRemoveBallEventHandler));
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
			ErrorMessage("PLAY-R cannot find saved script: " + realscript);
			return;
		}
		 // the aim of fileaccess in this case is the read the output file.
		Godot.FileAccess file = Godot.FileAccess.Open(realscript,Godot.FileAccess.ModeFlags.Read); 
		if(file == null){ // check if the script actually exists
			GD.Print("PLAY-R FAILED TO LOAD SCRIPT"); // it doesn't exist
			ErrorMessage("PLAY-R FAILED TO LOAD SCRIPT");
			return; // return to monke
		}
		// the blueprint is the file read as text
		string blueprint = file.GetAsText();
		file.Close(); // dont need you no more. so you can close the

		GD.Print("PLAY-R File Contents: " + blueprint);
		ProcessTextContent(blueprint); // runs a new method that reads the text file to identify relevant syntax
	}


	// This big method is the reason PLAY-R is able to read your code. It uses Regex to read the text file and identify keywords and phrases.
	public void ProcessTextContent(string content){
		string[] lines = content.Split("\n");
		foreach(string line in lines){
			string trimmedLine = line.Trim(); // removes whitespace (the weird empty spaces you see in text)
			if (trimmedLine.StartsWith("listy")) // checks if player is making a new list
			{
				GD.Print("Sunnuva");
			}
			else if (Regex.IsMatch(trimmedLine, @"bool\s+(\w+)\s*=\s*(.+)"))
			{
				Match boolmatch = Regex.Match(trimmedLine, @"bool\s+(\w+)\s*=\s*(.+)"); // checks for bool syntax
				if(boolmatch.Success){
					string boolletter = boolmatch.Groups[1].Value; // the initial (\w+) will now be saved as boolletter
					string trueorfalse = boolmatch.Groups[2].Value; // whether boolletter is true or false
					// checks list of variables for a boolean of the given letter and makes sure it is a boolean
					if (variables.ContainsKey($"bool {boolletter}") && variables[$"bool {boolletter}"] is bool)
					{
						try{
							bool fool = bool.Parse(trueorfalse); // attempt to parse the input
							variables[$"bool {boolletter}"] = fool; // gives the bool its new value
							EmitSignal(nameof(BoolChangeEventHandler), boolletter, fool);
						}
						catch{
							ErrorMessage($"{trueorfalse} IS NOT A BOOLEAN!!!"); // displays an error message
							return;
						}
						
					}
					else{
						ErrorMessage($" BOOL {boolletter} DOES NOT EXIST!!!"); // displays an error message
						return;
					}

				}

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
						if(list.Count < 5){ // makes sure list isn't at capacity
							if(allowedColors.Contains(valueadded)){
								list.Add(valueadded);
								GD.Print($"Added the value {valueadded} to {listname}");
								EmitSignal(nameof(ListBotAddBallEventHandler), listname, valueadded);
							}
							else{
								GD.Print("That is not a colour");
								ErrorMessage("INVALID COLOUR!!!");
							}	
						}
						else{
							GD.Print("There ain't enough space broski"); //
							ErrorMessage("NOT ENOUGH SPACE!!!!");
						}
						
						
					}
					else{
						GD.Print("ERROR!! FIND THIS LIST!!!!");
						ErrorMessage("Invalid List Detected!!!!");
					}
				}

			}
			// Did the user say that they wanted to remove sumthin????? Can't be a list?? Right?
			else if(Regex.IsMatch(trimmedLine,@"(\w+)\.remove\((.+)\)"))
			{
				Match removematchy = Regex.Match(trimmedLine,@"(\w+)\.remove\((.+)\)"); // Looks for the correct list remove syntax
				if(removematchy.Success)
				{
					// this makes the first part of the user input the lists name
					string nameoflist = removematchy.Groups[1].Value;
					// makes the second part of the user input the value they want to remove
					string valuename = removematchy.Groups[2].Value.Trim('"');
					if(variables.ContainsKey(nameoflist) && variables[nameoflist] is List<string> list) // checks if this is an actual list
					{
						if (list.Remove(valuename))
						{
							GD.Print($"Removed {valuename} from {nameoflist}");
							EmitSignal(nameof(ListBotRemoveBallEventHandler), nameoflist, valuename);
						}
						else{
							GD.Print($"Stoopid!!! Ain't no value named {valuename} in {nameoflist}!!!!!!!");
							ErrorMessage($"NO VALUE NAMED {valuename} IN {nameoflist}!!!!!!!");
						}
					}
					else{
						GD.Print("ERRORR!!!! WE CAN'T FIND THE LIST!!!!");
						ErrorMessage("ERRORR!! WE CAN'T FIND THE LIST!!!!");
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
						ErrorMessage($"Error: Variable {varName} not found.");
					}
				}
				else
				{
					GD.Print("Invalid variable assignment syntax.");
					ErrorMessage("Invalid variable assignment syntax.");
					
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
		//checks to see if the list is being indexed
		Match matcho = Regex.Match(speak,@"(\w+)\[(\d+)\]");
		if(matcho.Success){
			string lista = matcho.Groups[1].Value;
			string index = matcho.Groups[2].Value;
			try{
				if(variables[lista] is List<string> list){
					int intdex = int.Parse(index);
					string printme = list[intdex];
					Speak(printme);
					return;
				}
				else{
					ErrorMessage("INVALID LIST DETECTED");
					return;
				}
			}
			catch
			{
				GD.Print($"{lista} does not have an index of {index}");
				ErrorMessage($"{lista} does not have an index of {index}");
				return;
			}
		}
		//checks if the dictionary variables contains the stuf you inputted in the print statement
		if(variables.ContainsKey(speak)) 
		{
			string varString = variables[speak].ToString();

			//Outputs the contents of the list as a string
			if(variables[speak] is List<string> list){
				string output = "";
				for (int i = 0; i < list.Count; i++){
					output += list[i];
					if (i < list.Count - 1)
					{
						output += ", ";
					}
				}
				varString = output;
				GD.Print(output);
			}
			// outputs the value assign to the defined variable
			Speak(varString);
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
				ErrorMessage("ERROR WITH MATH!!!!");
				return;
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
		if(IsAnError){ // Error Messages take priority over speech
			return;
		}
		PurgeDialogue();
		GD.Print($"PLAY-R SAYS: {text}"); // prints out the text parameter to Godot's console
		dialogue.Visible = true;
		EmitSignal(nameof(SpeechEventHandler), text); // sends the inputted text to the environment script, which should send this to the dialogue box script
		dialogue.MakeText(text);
		//If an error message is going to appear, it will take priority
		canceldamessage.Cancel();
		canceldamessage = new CancellationTokenSource(); //reset token
		_ = HideOverheadMessageAfterDelay(canceldamessage.Token);
	}

	public void PurgeDialogue(){ // Clears any existing nonsense the player may be saying
		dialogue.dialogue.Text = "";
		dialogue.Visible = false;
	}
	public void ErrorMessage(string text){ // takses the text it will be saying as input
		GD.Print($"PLAY-R ERROR: {text}"); // prints out the text parameter to Godot's console
		if(!IsAnError){ // Makes sure there isn't an error message being displayed at the same time
			IsAnError = true; // An error has occured
			BrutallyMurderError();
			EmitSignal(nameof(ErrorEventHandler), text); // sends the inputted text to the environment script, which should send this to the dialogue box script
			failure.Visible = true;
			failure.MakeText(text);
			canceldamessage.Cancel();
			canceldamessage = new CancellationTokenSource(); //reset token
			_ = HideOverheadMessageAfterDelay(canceldamessage.Token);
		}

	}

	public void BrutallyMurderError(){ // Clears any existing errors that could have been displayed
		failure.dialogue.Text = "";
		failure.Visible = false;
	}

	private async Task HideOverheadMessageAfterDelay(CancellationToken token)
	{
		try{
			await Task.Delay((int)(DisplayDurationSeconds * 1000), token);
		}
		catch
		{
			return;
		}
		if (dialogue != null || failure != null)
		{
			dialogue.Visible = false;
			failure.Visible = false;
			IsAnError = false;
		}
		else{
			GD.Print("Error Message and speech bubble not found!!!");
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
				ErrorMessage("ERROR WITH MATH!!!!");
				return null;
			}
		}
		// Otherwise, treat it as a string and remove quotation marks
		return value.Trim('"');
	}
}
