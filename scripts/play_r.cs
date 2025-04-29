using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.ComponentModel.DataAnnotations.Schema;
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


	[Export]
	private AnimatedSprite2D animations;
	string[] allowedColours = { "red", "blue", "green", "yellow", "purple", "pink", "orange", "white", "black"};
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
	//This is a variable that will temporarily store information like variables
	private Dictionary<string, object> tempStorage = new Dictionary<string, object>();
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
	public delegate void ListBotUpdateBallEventHandler(string name, int index, string colour);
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
		// Adds all of the signals that the player script sends to the other nodes
		AddUserSignal(nameof(BoolChangeEventHandler));
		AddUserSignal(nameof(ErrorEventHandler));
		AddUserSignal(nameof(VariableUpdatedEventHandler));
		AddUserSignal(nameof(ListBotAddBallEventHandler));
		AddUserSignal(nameof(ListBotUpdateBallEventHandler));
		if (!HasSignal(nameof(SpeechEventHandler)))
		{
			AddUserSignal(nameof(SpeechEventHandler)); 
		}
		if (!HasSignal(nameof(ListBotEventHandler)))
		{
			AddUserSignal(nameof(ListBotEventHandler));
		}
		if (!HasSignal(nameof(ListBotRemoveBallEventHandler)))
		{
			AddUserSignal(nameof(ListBotRemoveBallEventHandler));
		}


	}

	//Method used for stopping the player's movement once they reach the flagpole
	public void StopMovement()
	{
		CanMove = false;
		Velocity = Vector2.Zero;
	}

	//Adds a variable to the player's variable dictionary so they can be used later
	public void SetVariable(string key, object value)
	{
		variables[key] = value;
	}

	//Adds a variable to the player's tempstorage dictionary so they can be used later
	public void SetTempStorage(string storee, object type) 
	{
		tempStorage[storee] = type;
	}

// Handles all of the movement stuff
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
		// Play "idle" when landing and not moving horizontally
		if (Mathf.Abs(velocity.X) < Mathf.Epsilon && CanMove && CanDoAnything)
		{
			animations.Play("idle");
		}
	}

	// Handle jump with coyote time
	// It does that by checking if space has been pressed, then checks that the coyotetimer is not zero and finally makes sure the player can actually move at the moment
	if (Input.IsActionJustPressed("ui_accept") && _coyoteTimer > 0 && CanMove && CanDoAnything)
	{
		animations.Stop();
		animations.Play("jump");
		velocity.Y = JumpVelocity;
		_coyoteTimer = 0; // Disable coyote time after jump
	}
	else if (IsOnFloor() && Mathf.Abs(velocity.Y) < Mathf.Epsilon && Mathf.Abs(velocity.X) < Mathf.Epsilon && CanMove && CanDoAnything)
	{
		animations.Play("idle"); // Ensure idle plays when standing still on the ground
	}
	else if (!IsOnFloor() && Mathf.Abs(velocity.Y) > Mathf.Epsilon)
	{
		// You might want a different "fall" animation here
		// animations.Play("fall");
	}


	// Handle movement and sprite flipping
	if (CanMove && CanDoAnything)
	{
		float direction = Input.GetAxis("ui_left", "ui_right");

		if (direction != 0)
		{
			// Play "walk" animation whenever there's intended horizontal movement
			animations.Play("walk");
			animations.FlipH = direction < 0; // Set flip based on direction
			velocity.X = direction * Speed;
		}
		else // Not moving horizontally
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			if (IsOnFloor() && Mathf.Abs(velocity.Y) < Mathf.Epsilon)
			{
				animations.Play("idle");
			}
		}
	}
	else if (IsOnFloor() && Mathf.Abs(velocity.Y) < Mathf.Epsilon) // Play "idle" if not allowed to move and on the ground
	{
		animations.Play("idle");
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

	// A new method that attempts to perform a regex match and return the output if their is one
	//This code was very helpful.
	public static bool TryMatch(string input, string pattern, out Match match)
	{
		match = Regex.Match(input, pattern);
		return match.Success;
	}

	// ProcessTextContent checks if the is a repeat loop and runs ProcessCommand for however long the loop is.
	public void ProcessTextContent(string content)
	{
		string[] lines = content.Split("\n");
		for (int i = 0; i < lines.Length; i++)
		{
			string trimmedLine = lines[i].Trim();

			// Loop detection
			if (Regex.IsMatch(trimmedLine, @"repeat\s+(\d+)\s*\{"))
			{
				// Tries to parse the regex result of trimmedline; whether or not a repeat loop is in the whole text file.
				int loopCount = int.Parse(Regex.Match(trimmedLine, @"repeat\s+(\d+)").Groups[1].Value);
				List<string> loopBlock = new List<string>();

				i++; // Move past the "repeat" line
				while (i < lines.Length && !lines[i].Contains("}"))
				{
					loopBlock.Add(lines[i].Trim());
					i++; // Increments to continue the loop
				}

				// Now repeat the block
				for (int w = 0; w < loopCount; w++)
				{
					foreach (string loopLine in loopBlock)
					{
						// Runs ProcessCommand which is the method that actually handles the rest
						// of the content within the files.
						ProcessCommand(loopLine); 
					}
				}
				continue; // Skip further processing for loop block lines
			}
			
			// Everything else uses: ProcessCommand(trimmedLine);
			ProcessCommand(trimmedLine);
		}
	}
	// This big method is the reason PLAY-R is able to read your code. It uses Regex to read the text file and identify keywords and phrases.
	public void ProcessCommand(string content){
		string[] lines = content.Split("\n");
		foreach(string line in lines){
			string trimmedLine = line.Trim(); // removes whitespace (the weird empty spaces you see in text)
			if (trimmedLine.StartsWith("#")) // checks if player is making a comment
			{
				GD.Print("This is a comment, so ignore this");
				return;
			}
			// Code for changing boolean values
			else if (Regex.IsMatch(trimmedLine, @"bool\s+(\w+)\s*=\s*(.+)"))
			{
				// trys to runs a method for changing bools
				if(TryBoolChange(trimmedLine)){
					return;
				}
				else{
					return;
				}

			}
			//Code in case the user wants to set a variable in the list at a certain index to something else
			else if(Regex.IsMatch(trimmedLine, @"(\w+)\[(\d+)\]\s*=\s*(.+)")){
				Match indexmatch = Regex.Match(trimmedLine, @"(\w+)\[(\d+)\]\s*=\s*(.+)");
				if(indexmatch.Success)
				{
					string listname  = indexmatch.Groups[1].Value;
					// The number of the index of the list
					string indexnumber = indexmatch.Groups[2].Value;
					// The new value they want to add to the list
					string newvalue = indexmatch.Groups[3].Value;
					//checks if variables list contains the entered listname and if the entered exists but is actually a list
					if(variables.ContainsKey(listname) && variables[listname] is List<string> list && !(listname == "tuplebot"))
					{
						GD.Print("STEP 1!!!!");
						TryParseIndexNumber(list, listname, indexnumber, newvalue);
						return;
						

					}
					else if(listname == "tuplebot"){
						ErrorMessage("Cannot change values in tuple");
					}
					else{
						ErrorMessage($"list {listname} does not exist.");
						return;
					}
				}

			}
			// Did the user say that they wanted to add sumthin????? Is this a list???
			else if (Regex.IsMatch(trimmedLine, @"(\w+)\.add\((.+)\)")) 
			{
				// runs a method that trys to add input to the list
				TryAddToList(trimmedLine);
				return;

			}
			// Did the user say that they wanted to remove sumthin????? Can't be a list?? Right?
			else if(Regex.IsMatch(trimmedLine,@"(\w+)\.remove\((.+)\)"))
			{
				// runs a method that trys to remove input from list
				TryRemoveFromList(trimmedLine);
				return;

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
						// the variable exists in varname, so it sends a signal to the level node
						object assignedValue = ParseValue(value);
						variables[varName] = assignedValue;
						EmitSignal(nameof(VariableUpdatedEventHandler), varName, value);
						GD.Print($"Variable {varName} updated to: {assignedValue}");
						return; // Ends process command on this line of code and moves onto the next
					}
					else
					{
						
						ErrorMessage($"Error: Variable {varName} not found.");
						return;
					}
				}
				else
				{
					ErrorMessage("Invalid variable assignment syntax.");
					return;
					
				}
			}
			// Checks if user is trying to create new variable.
			else if (Regex.IsMatch(trimmedLine,@"(\w+)\s+(\w+)\s*=\s*(.+)"))
			{
				TryAddToTempStorage(trimmedLine);
				return;
			}
			// Handles print statements
			else if (trimmedLine.StartsWith("print"))
			{
				Match match = Regex.Match(trimmedLine, @"print\((.+?)\)");
				if (match.Success)
				{
					string printcontent = match.Groups[1].Value.Trim();
					// Remove quotes and print
					string literalText = printcontent.Substring(1, printcontent.Length - 2);
					ReviewSpeak(printcontent);
					return;
				}
			}
			else if(trimmedLine == ""){
				GD.Print("They haven't entered anything");
				return;
			}
			// There is no definition for what was just entered
			ErrorMessage($"PLAY-R DOES NOT UNDERSTAND {trimmedLine}");
		}
	}


	// Reviews the text it is speaking to determin which method to run.
	private void ReviewSpeak(string speak){
		if(TryMatch(speak,@"(\w+)\[(\d+)\]", out Match matcho))
		{
			SpeakingListIndex(matcho.Groups[1].Value, matcho.Groups[2].Value);
		}
		else if(Regex.IsMatch(speak, "^['\"].*['\"]$")) {
			Speak(speak.Substring(1, speak.Length - 2)); // Safely remove leading/trailing quotes
		}
		else if(variables.ContainsKey(speak))
		{
			ListOutput(speak);
		}
		else if(tempStorage.ContainsKey(speak))
		{
			TempStorageOutput(speak);
		}
		else if(int.TryParse(speak, out int result)){
			Speak(result.ToString());
		}
		else if(speak.Contains("+") || speak.Contains("-") || speak.Contains("*") || speak.Contains("/") && !speak.Contains('"'))
		{
			CalculateAnswer(speak);
		}
		else{
			ErrorMessage($"Variable {speak} not found.");
		}
	}

	// Method for responsible if user wants to print out the
	// value at a specific list index
	//e.g print(list[0])
	private void SpeakingListIndex(string lista, string index)
	{
		try{
			if(variables[lista] is List<string> list){
				// Finds list inside variable and sets the value
				//at the wanted index to a string
				int intdex = int.Parse(index);
				string printme = list[intdex];
				Speak(printme);
				return;
			}
			else if(tempStorage[lista] is List<string> list2){
				int intdex = int.Parse(index);
				string printme = list2[intdex];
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

// Method used for outputting the contents of lists
	private void ListOutput(string speak)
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

	private void TempStorageOutput(string speak)
	{
		string varString = tempStorage[speak].ToString();
		Speak(varString);
	}

	private void CalculateAnswer(string speak) 
	{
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

	static double EvaluateExpression(string expression)
	{
		DataTable table = new DataTable(); // Does Mathy stuff
		return Convert.ToDouble(table.Compute(expression, "")); // Useful for math
	}

	public async void Speak(string text){ // takses the text it will be saying as input
		if(IsAnError){ // Error Messages take priority over speech
			return;
		}
		PurgeDialogue();
		GD.Print($"PLAY-R SAYS: {text}"); // prints   out the text parameter to Godot's console
		dialogue.dialogue.Text = null;
		dialogue.Visible = true;
		EmitSignal(nameof(SpeechEventHandler), text); // sends the inputted text to the environment script, which should send this to the dialogue box scripts
		//If an error message is going to appear, it will take priority
		canceldamessage.Cancel();
		canceldamessage = new CancellationTokenSource(); //reset Token
		var token = canceldamessage.Token;
		await dialogue.MakeText(text, token);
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

	private bool TryBoolChange(string trimmedLine)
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
					//sends signal to update value of the boolean
					EmitSignal(nameof(BoolChangeEventHandler), boolletter, fool);
					return true;
				}
				catch{
					ErrorMessage($"{trueorfalse} IS NOT A BOOLEAN!!!"); // displays an error message
					return false;
				}
						
			}
			else{
				ErrorMessage($" BOOL {boolletter} DOES NOT EXIST!!!"); // displays an error message
				return false;
			}

		}
		return false;
	}

	private void TryAddToList(string trimmedLine)
	{
		Match addmatch = Regex.Match(trimmedLine, @"(\w+)\.add\((.+)\)"); // checks for the syntax to add stuff to a list
		if(addmatch.Success)
		{
			string listname = addmatch.Groups[1].Value;
			string valueadded = addmatch.Groups[2].Value.Trim('"').Trim('\''); // Removes potential double or single quotes
			if(variables.ContainsKey(listname) && variables[listname] is List<string> list && !(listname == "tuplebot"))  // checks if this is an actual list
			{
				if(list.Count < 5){ // makes sure list isn't at capacity
					if(allowedColours.Contains(valueadded)){
						// adds the colour to the listbot's internal list
						list.Add(valueadded);
						GD.Print($"Added the value {valueadded} to {listname}");
						//Emits signal to visually add ball to the listbot
						EmitSignal(nameof(ListBotAddBallEventHandler), listname, valueadded);
					}
							// checks if temps storage contains the value, then checks if it is a string and if the string is a colour
					else if(tempStorage.ContainsKey(valueadded) && tempStorage[valueadded] is string && allowedColours.Contains(tempStorage[valueadded])){
						string colouradded = (tempStorage[valueadded].ToString());
						// adds the colour to the listbot's internal list
						list.Add(colouradded);
						GD.Print($"Added {colouradded} to {listname}");
						//Emits signal to visually add ball to the listbot
						EmitSignal(nameof(ListBotAddBallEventHandler), listname, colouradded);
					}
					else{
						GD.Print($"{valueadded} is now illegal");
						ErrorMessage("INVALID COLOUR!!!");
					}	
				}
				else{
					ErrorMessage("NOT ENOUGH SPACE!!!!");
				}
						
						
			}
			else if(listname == "tuplebot"){
				ErrorMessage("Cannot change values in tuple");
			}
			else{
				ErrorMessage("Invalid List Detected!!!!");
			}
		}
	}

	private void TryRemoveFromList(string trimmedLine)
	{
		Match removematchy = Regex.Match(trimmedLine,@"(\w+)\.remove\((.+)\)"); // Looks for the correct list remove syntax
		if(removematchy.Success)
		{
			// this makes the first part of the user input the lists name
			string nameoflist = removematchy.Groups[1].Value;
			// makes the second part of the user input the value they want to remove
			string valuename = removematchy.Groups[2].Value.Trim('"').Trim('\'');
			if(variables.ContainsKey(nameoflist) && variables[nameoflist] is List<string> list && !(nameoflist == "tuplebot")) // checks if this is an actual list
			{
				// if listbot's internal list contains the user input valuename, then remove it
				if (list.Remove(valuename))
				{
					GD.Print($"Removed {valuename} from {nameoflist}");
					// signal that tells listbot to remove the selected ball
					EmitSignal(nameof(ListBotRemoveBallEventHandler), nameoflist, valuename);
				}
				// checks if the ball the user wants to remove is in temp storage
				else if(tempStorage.ContainsKey(valuename) && tempStorage[valuename] is string && allowedColours.Contains(tempStorage[valuename])){
					string colourremoved = (tempStorage[valuename].ToString());
					if (list.Remove(colourremoved)) // removes the colour from the listbot's list
					{
						GD.Print($"Removed {colourremoved} from {nameoflist}");
						// Sends signal so that listbot container can destroy visual representation of the colour
						EmitSignal(nameof(ListBotRemoveBallEventHandler), nameoflist, colourremoved);

					}
					else{
						// This part
						ErrorMessage($"string {colourremoved} is not in list");
					}

				}
				else{
					ErrorMessage($"NO VALUE NAMED {valuename} IN {nameoflist}!!!!!!!");
				}
			}
			else if(nameoflist == "tuplebot"){
				ErrorMessage("Cannot change values in tuple");
			}
			else{
				ErrorMessage("ERRORR!! WE CAN'T FIND THE LIST!!!!");
			}
		}
	}

	private void TryAddToTempStorage(string trimmedLine)
	{
		Match newmatch = Regex.Match(trimmedLine,@"(\w+)\s+(\w+)\s*=\s*(.+)");
		if (newmatch.Success)
		{
			string variabletype = newmatch.Groups[1].Value;
			string variablename = newmatch.Groups[2].Value;
			string variablevalue = newmatch.Groups[3].Value;
			if(variables.ContainsKey(variablename)){
				// displays that the variable name  entered already exists in scene
				ErrorMessage($"Variable {variablename} already exists");
					
			}
			else{
				if(variabletype == "string"){
					if ((variablevalue.StartsWith("\"") && variablevalue.EndsWith("\"")) || (variablevalue.StartsWith("\'") && variablevalue.EndsWith("\'"))) {
						variablevalue = variablevalue.Substring(1, variablevalue.Length - 2);
						//checks that the newly defined variable to make sure that it isn't in the variables list
						SetTempStorage(variablename, variablevalue);
						GD.Print($"Setting variablename {variablename} to variablevalue {variablevalue}");
					}
					else{
						ErrorMessage($"INVALID INPUT FOR STRING!");
						
					}
				}
				else if(variabletype == "int")
				{
					try{
						int truenumber = int.Parse(variablevalue);
						SetTempStorage(variablename, truenumber);
						GD.Print($"Setting variablename {variablename} to variablevalue {truenumber}");
					}catch{
						ErrorMessage($"{variablevalue} is not a number");
					}
						
				}

			}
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
	private void TryParseIndexNumber(List<string> list, string listname, string indexnumber, string newvalue)
	{
		if (int.TryParse(indexnumber, out int index) && index >= 0 && index < list.Count)
		{
			GD.Print("STEP 2!!!!");
			CheckAllowedColours(list, listname, index, newvalue);
		}
		else
		{
			GD.Print("STEP 2!!!!");
			CheckTempStorage(list, listname, indexnumber, newvalue);
		}

	}
// Checks temp storage to see if the value the user wants to include in the list is there.
	private void CheckTempStorage(List<string> list, string listname, string indexnumber, string newvalue)
	{
		if (tempStorage.ContainsKey(indexnumber) && tempStorage[indexnumber] is int)
		{
			int actualindexnumber = (int)tempStorage[indexnumber]; // Explicitly cast to int

			if (actualindexnumber >= 0 && actualindexnumber < list.Count)
			{
				GD.Print("STEP 3!!!!");
				CheckAllowedColours(list, listname, actualindexnumber, newvalue);
			}
			else
			{
				ErrorMessage($"'number' {indexnumber} is out of range for {listname}. Valid range: 0 to {list.Count - 1}.");
			}
		}
		else
		{
			ErrorMessage($"'{indexnumber}' is not a valid integer index for {listname}.");
		}
	}

	//Checks if user input matches a defined colour
	private void CheckAllowedColours(List<string> list, string listname, int index, string newvalue)
	{
		if(allowedColours.Contains(newvalue)){
			list[index] = newvalue;
			GD.Print("STEP 4!!!!");
			Speak($"Updated List");
			EmitSignal(nameof(ListBotUpdateBallEventHandler), listname, index, newvalue);
		}
		else if(tempStorage.ContainsKey(newvalue) && tempStorage[newvalue] is string && allowedColours.Contains(tempStorage[newvalue])){
			string colourtoupdate = (tempStorage[newvalue].ToString());
			list[index] = colourtoupdate;
			GD.Print("STEP 4!!!!");
			Speak($"Updated List");
			EmitSignal(nameof(ListBotUpdateBallEventHandler), listname, index, colourtoupdate);
		}
		else{
			CheckIfListIndex(list, listname, index, newvalue);
		}
	}
	// Checks if the list index actually exists
	private void CheckIfListIndex(List<string> list, string listname, int index, string newvalue)
	{
		if(TryMatch(newvalue, @"(\w+)\[(\d+)\]", out Match theresult)){
			GD.Print("STEP 5!!!!");
			string newlistname = theresult.Groups[1].Value;
			string newindexnumber = theresult.Groups[2].Value;
			CheckIfActualList(list, listname, index, newvalue, newlistname, newindexnumber);
		}
		else
		{
			ErrorMessage($"{newvalue} is not a valid colour.");
		}
	}


	private void CheckIfActualList(List<string> list, string listname, int index, string newvalue, string newlistname, string newindexnumber)
	{
		if(variables.ContainsKey(newlistname) && variables[newlistname] is List<string> listtwo){
		//rest of code
			if(int.TryParse(newindexnumber, out int number) && number >= 0 && number < listtwo.Count){
				if(allowedColours.Contains(listtwo[number])){
					GD.Print("STEP 6!!!!");
					newvalue = listtwo[number];
					GD.Print($"And the new value is {newvalue}");
					list[index] = newvalue;
					Speak($"NEW VALUE IS {newvalue}");
					// Sends signal to listbot to change values inside of listbot
					EmitSignal(nameof(ListBotUpdateBallEventHandler), listname, index, newvalue);
				}
				else{
					ErrorMessage($"{newvalue} is not a valid colour.");
				}
			}
			else{
				ErrorMessage($"'number' {newindexnumber} is not a valid index for {listtwo}.");
			}

		}
		else{
			ErrorMessage($"list {newlistname} does not exist.");
		}
	}
}
