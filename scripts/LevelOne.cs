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

		[Export] FlagPole flagpole;
		[Export] LevelComplete lvlcomplete;
		[Export] Arrow arrowhead;
		string savedScript;

		[Signal]
		public delegate void CutsceneStartEventHandler(); // custom signal for cutscene
		private Dictionary<string, object> variables = new Dictionary<string, object>();
		private bool FirstTime = true;
		private bool LevelFinished = false;
		private bool GameEnded = false;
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
		flagpole.Connect(nameof(FlagPole.LevelEndedEventHandler), new Callable(this, nameof(EndLevel)));
		lvlcomplete.Visible = false;
		lvlcomplete.level = "1_1";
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
	}

	public void AddToDict(string key, object value)
	{
		variables[key] = value;
	}

	public void VariableChanged(string name, string value)
	{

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

	public void EndLevel(bool ghoul)
	{
		LevelFinished = true;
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
			arrowhead.Visible = false;
			WaitPrint();
			
		}
		else if(command == "move"){
			GD.Print("Wait for User to move");
			player.CanMove = true;
		}
	}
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
		if(LevelFinished){
			if(!GameEnded){
				FinishedLevel() ;
			}
		}
	}

	public void FinishedLevel()
	{
		GameEnded = true;
		code.PlayerCanCode = false;
		code.Visible = false;
		player.CanDoAnything = false;
		player.CanMove = false;
		player.StopMovement();
		lvlcomplete.Visible = true;
	}

}
