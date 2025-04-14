using Godot;
using System;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks.Dataflow;
using System.Text.RegularExpressions;

public partial class QwertyText : Node2D
{
	private RichTextLabel texty;
	private List<string> dialogueChunks = new List<string>();
	private int currentChunkIndex = 0;
	private bool isWaiting = false;

	private bool textfinished = false;

	public string scene;
	
	public string tutorialText = "";
	public string tutorialScript = "res://scripts/TutorialScript.txt"; // saves the script of the player's input as a string
	[Signal]
	public delegate void AwaitCommandsEventHandler(string text); // this signal is used for idk tbh
	public override void _Ready()
	{
		texty = GetNode<RichTextLabel>("Text");
		if (!HasSignal(nameof(AwaitCommandsEventHandler)))
		{
			AddUserSignal(nameof(AwaitCommandsEventHandler)); 
		}
		else
		{
			GD.Print("Signal AwaitCommandsEventHandler does not exist!");
		}

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Check for button press (e.g., Spacebar)
		if (isWaiting && Input.IsActionJustPressed("ui_accept")) // use your button input action
		{
			isWaiting = false;
			DisplayDaNextChunk();
		}
	}
	
	public void ReadTutorial(){
		scene = "tutorial";
		GD.Print("Reading Tutorial Data");
		string realscript = ProjectSettings.GlobalizePath(tutorialScript);
		GD.Print("The REAL script is located here: " + realscript); // checking the larger filepath for the script. will be removed in the future
			// Write the tutorial text to the file
		/*string tutorialText = @"Oh great, another walking toaster for me to babysit. Lucky me.
		Welcome to PLAY-R, where I—QWERTY, your vastly superior virtual assistant—will attempt to teach you the basics without losing my circuits.
		Let's see if your vocal processor even works. Start with a simple message.
		Drumroll, please... Hello World!
		To print this masterpiece of programming, type exactly: print(""Hello World"").
		Yes, with the parentheses. Yes, with the quotes. No, you can't freestyle it. Now, try not to mess this up! print(""Hello World"")"; */
		tutorialText =@"Skipped the tutorial";
		try
		{
			File.WriteAllText(realscript, tutorialText);
			GD.Print("Tutorial text written to file.");
		}
		catch (Exception ex)
		{
			GD.Print($"Error writing tutorial text: {ex.Message}");
			return; // Exit if writing fails
		}
		if(!File.Exists(realscript)){
			GD.Print("QWERTY cannot find saved script: " + realscript);
			return;
		}
		 // the aim of fileaccess in this case is the read the output file.
		Godot.FileAccess file = Godot.FileAccess.Open(realscript,Godot.FileAccess.ModeFlags.Read); 
		if(file == null){ // check if the script actually exists
			GD.Print("QWERTY FAILED TO LOAD SCRIPT"); // it doesn't exist
			return; // return to monke
		}
		// the blueprint is the file read as text
		string output = file.GetAsText();
		file.Close(); // dont need you no more. so you can close the thingy
		//Read(output); not just reading the whole text file
		dialogueChunks = SplitTextIntoLittleChunks(output);
		DisplayDaNextChunk();
	
	}

	public void ContinueTutorial(){
		scene = "conttutorial";
		textfinished = false;
		currentChunkIndex = 0;
		texty.Text = "";
		GD.Print("Continuing to read Tutorial Data");
		string realscript = ProjectSettings.GlobalizePath(tutorialScript);
		GD.Print("The REAL script is located here: " + realscript); // checking the larger filepath for the script. will be removed in the future
		tutorialText = @"Ok, so you are capable of basic speech.
		Now let's see if you movement systems are functioning correctly.
		Try moving around this area."; 
		// tutorialText = "Skipped";


		//Read(output); not just reading the whole text file
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("CONT TUTORIAL DIALOGUE CHUNKS!!!!!!");
		DisplayDaNextChunk();
	}

	public void BoolLessonStart()
	{
		scene = "boolstart";
		currentChunkIndex = 0;
		GD.Print("Starting new text for boolean lesson");
		texty.Text = "";

		
		tutorialText = @"This tutorial will be centered around booleans. A boolean is a data type with only two possible values.
		These are read by computers as 1s and 0s. Though you humans will typically refer to the two options as true or false.
		Above me, you should notice an insect shaped robot. This is known as boolbot. They are little creatures that light up or dim down whether or not its value is true or false. 
		Try seeing if you are able to change its value. Remember that you can see find the name of entity in the game by hovering the mouse cursor over them.";
		dialogueChunks = SplitTextIntoLittleChunks(tutorialText);
		GD.Print("CONT TUTORIAL DIALOGUE CHUNKS!!!!!!");
		DisplayDaNextChunk();

	}

	private List<string> SplitTextIntoLittleChunks(string texo){
		List<string> chunks = new List<string>(); // creates a new instance of a list to store stuff
		// splits up the text file into different chunks when it sees the displayed characters below
		string[] sentences = texo.Split(new char[] {'.','?','!','*'}, System.StringSplitOptions.RemoveEmptyEntries);
		GD.Print("Split Text works!");
		foreach (string sentence in sentences)
		{
			chunks.Add(sentence.Trim()); //Goodbye Whitespace
		}
		GD.Print("returning chunks!");
		return chunks;
	}

	private async void DisplayDaNextChunk()
	{
		//checks to make sure that the current chunk is less than the total amount of chunks
		if (currentChunkIndex < dialogueChunks.Count){
			string chunk = dialogueChunks[currentChunkIndex];
			currentChunkIndex++; // increases chunk index
			await Read(chunk);
			isWaiting = true;
		}
		else{
			GD.Print("Dialogue finished");
			if(scene == "tutorial"){
				EmitSignal(nameof(AwaitCommandsEventHandler), "print");
			}
			else if(scene == "conttutorial"){
				EmitSignal(nameof(AwaitCommandsEventHandler), "move");
			}
			else if(scene == "boolstart"){
				EmitSignal(nameof(AwaitCommandsEventHandler), "boolone");
			}
		}

	}

	public async Task Read(string text)
	{
		texty.Text = "";
		float appeartime = 0.5f;	// time it takes for each char to appear
		float speed = appeartime / (float)(text.Length - 1);
		foreach(char c in text){
			texty.Text += c;
			await ToSignal(GetTree().CreateTimer(speed), Timer.SignalName.Timeout);
		}
	}
}
