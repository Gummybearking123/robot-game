using System.Reflection.PortableExecutable;
using Godot;
using System;
using System.Threading.Tasks; // NEEDED FOR TASKS
using System.Collections;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF
using System.IO;
using System.Threading.Tasks.Dataflow; //NEEDED FOR ASYNC STUFF
using System.Text.RegularExpressions;
using System.Threading; // Add this line
public partial class LevelOne : Node2D
{
		CodeUI code;
		play_r player;
		PlayrText dialogue;

		ErrorText failure;
		Qwerty qwerty;
		QwertyText qwertext;
		movingplat plat;
		string savedScript;

		[Signal]
		public delegate void CutsceneStartEventHandler(); // custom signal for cutscene
		private Dictionary<string, object> variables = new Dictionary<string, object>();
		private bool FirstTime = true;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		savedScript = "res://scripts/output.txt"; // saves the script of the player's input as a string
		code = GetNode<CodeUI>("CodeUI"); //defines canvaslayer
		player = GetNode<play_r>("PLAY-R"); //defines player
		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); //defines PlayrText
		failure = GetNode<ErrorText>("PLAY-R/ErrorText"); //defines PlayrText
		qwerty = GetNode<Qwerty>("QWERTY");
		qwertext = GetNode<QwertyText>("QWERTY/QwertyText");
		plat = GetNode<movingplat>("movingplat");
		GD.Print($"CodeUI: {code}");
		GD.Print($"CharacterBody2D: {player}");
		GD.Print($"PlayrText: {dialogue}");
		GD.Print($"Qwerty: {qwerty}");
		GD.Print($"QwertyText: {qwertext}");
		// The code below simply exists to connect the signal to the child node
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		player.Connect(nameof(play_r.ErrorEventHandler), new Callable(this, nameof(ErrorReceived)));
		player.Connect(nameof(play_r.VariableUpdatedEventHandler), new Callable(this, nameof(VariableChanged)));
		qwertext.Connect(nameof(QwertyText.AwaitCommandsEventHandler), new Callable(this, nameof(ReceivedTextCommand)));
		/* Check and see if this is the first time this level has been loaded
		   and if it is, then we can run the cutscene */
		if(FirstTime)
		{
			FirstTime = false;
			GD.Print("FirstTime has been set to false!!!");
			player.CanMove = false;
			code.Visible = false;
			player.CanDoAnything = false;
			qwerty.Tutorial();
		}
		player.SetVariable("movingplat", plat.Speed);
		GD.Print($"Added moving plat to PLAY-R's dictionary with a speed of {plat.Speed}");
	}

	public void AddToDict(string key, object value)
	{
		variables[key] = value;
	}

	public void VariableChanged(string name, string value)
	{
		if(name == "movingplat"){
			
			float realvalue;
			if (float.TryParse(value, out realvalue)){
				plat.ChangePlatformSpeed(realvalue);
			}
			else{
				GD.Print($"ERROR!!! Could not parse '{value}'");
			}
		}
	}

	public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

	}

	//displays the text the player entered
	public void SpeechReceived(string text){
		GD.Print("Received Speech!!");

	}
	//displays the error the player received
	public void ErrorReceived(string text){
		GD.Print("Received Error!!");
		dialogue.Visible = false;

	}


	//checks to see if the player is able to code right now.
	public void CanPlayerCode(bool canthey)
	{
		GD.Print("WE RECEIVED IT!!!!!");
		GD.Print($"canthey value: {canthey}"); //added for debugging.
		player.CanDoAnything = canthey; //use PLAY-R ain't doin nuthin!
		player.Velocity = Vector2.Zero; // Stop all movement immediately.
		player.MoveAndSlide(); // Apply the stopped velocity to prevent sliding.
	}

	public void ReceivedTextCommand(string command){
		GD.Print($"Received command : {command}");
		code.PlayerCanCode = true;
		code.Visible = true;
		GD.Print("IT WENT THROUGH!!!!!! ITS COOOOMING HOME!!!!!!");
		player.CanDoAnything = true;
		if(command == "print"){
			GD.Print("Wait for User to input print");
			WaitPrint();
		}
		else if(command == "move"){
			GD.Print("Wait for User to move");
			player.CanMove = true;
		}
	}
	// public async Task WaitPrint(){
	// 	string realscript = ProjectSettings.GlobalizePath(savedScript);
	// 	GD.Print("The REAL script is located here: " + realscript); // checking the larger filepath for the script. will be removed in the future
	// 	if(!File.Exists(realscript)){
	// 		GD.Print("PLAY-R cannot find saved script: " + realscript);
	// 		return;
	// 	}
	// 	Godot.FileAccess file = Godot.FileAccess.Open(realscript,Godot.FileAccess.ModeFlags.Read); 
	// 	if(file == null){ // check if the script actually exists
	// 		GD.Print("PLAY-R FAILED TO LOAD SCRIPT"); // it doesn't exist
	// 		return; // return to monke
	// 	}
	// 	string textfile = file.GetAsText();
	// 	File.WriteAllText(realscript, "nothing"); //Simulate file write.
	// 	while (true)
	// 	{
	// 		if (File.Exists(realscript))
	// 		{
	// 			file = Godot.FileAccess.Open(realscript, Godot.FileAccess.ModeFlags.Read);
	// 			if(file != null)
	// 			{
	// 				string currentText = file.GetAsText();
	// 				file.Close();

	// 				if (currentText == "print(\"Hello World\")")
	// 				{
	// 					GD.Print("File content changed to 'print(\"Hello World\")'");
	// 					break; // Exit the loop when the content matches
	// 				}
	// 			}
	// 		}
	// 		await Task.Delay(100); // Check every 100 milliseconds
	// 	}

	// 	// Do other stuff after the file content changes
	// 	GD.Print("Doing other stuff...");
	// 	qwerty.ContTutorial();
	// // .....

	// }

		public async Task WaitPrint(){
			while (!player.CanMove){
				if (dialogue.fulltext == "Hello World")
				{
					GD.Print("File content changed to 'print(\"Hello World\")'");
					break; // Exit the loop when the content matches
				}
			await Task.Delay(100); // Check every 100 milliseconds
			}

		// Do other stuff after the file content changes
		GD.Print("Doing other stuff...");
		qwerty.ContTutorial();
		}


	// .....

	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

}
