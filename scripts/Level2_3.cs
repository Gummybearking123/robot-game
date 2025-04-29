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
public partial class Level2_3 : Node2D
{
	[Export]	CodeUI code;
	[Export]	play_r player;
	[Export]	PlayrText dialogue;
	[Export]	ErrorText failure;
	[Export]	Qwerty qwerty;
	[Export]	QwertyText qwertext;
	[Export]	ListBot listbot;
	[Export]	TupleBot tupleBot;
	[Export] 	FlagPole flagpole;
	[Export]	LevelComplete lvlcomplete;
	private bool LevelFinished = false;
	private bool GameEnded = false;
	private bool FirstTime = true;
	private Dictionary<string, ListBot> ListBots = new Dictionary<string, ListBot>();

	private Dictionary<string, object> variables = new Dictionary<string, object>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); // defines PlayrText
		failure = GetNode<ErrorText>("PLAY-R/ErrorText"); // defines ErrorText
		qwertext = GetNode<QwertyText>("QWERTY/QwertyText"); // defines QwertyText
		GD.Print($"QwertyText: {qwertext}");
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		player.Connect(nameof(play_r.ErrorEventHandler), new Callable(this, nameof(ErrorReceived)));
		player.Connect(nameof(play_r.BoolChangeEventHandler), new Callable(this, nameof(BoolAssign)));
		player.Connect(nameof(play_r.ListBotAddBallEventHandler), new Callable(this, nameof(ListBotAdder)));
		player.Connect(nameof(play_r.ListBotRemoveBallEventHandler), new Callable(this, nameof(ListBotRemover)));
		player.Connect(nameof(play_r.ListBotUpdateBallEventHandler), new Callable(this, nameof(ListBotUpdater)));
		qwertext.Connect(nameof(QwertyText.AwaitCommandsEventHandler), new Callable(this, nameof(ReceivedTextCommand)));
		flagpole.Connect(nameof(FlagPole.LevelEndedEventHandler), new Callable(this, nameof(EndLevel)));
		lvlcomplete.Visible = false;
		lvlcomplete.level = "2_3";
		ListBots.Add("listbot", listbot);
		player.SetVariable("listbot", listbot.listeroonie); // adds this listbot to the player's dictionary
		tupleBot.AddBall("green");
		tupleBot.AddBall("white");
		tupleBot.AddBall("blue");
		tupleBot.AddBall("yellow");
		player.SetVariable("tuplebot",tupleBot.tuplovania); // adds this tuplebot to the player's dictionary
		if(FirstTime)
		{
			FirstTime = false;
			GD.Print("FirstTime has been set to false!!!");
			player.CanMove = false;
			code.Visible = false;
			player.CanDoAnything = false;
			qwertext.Visible = true;
			qwertext.TupleBot();
		}
		
	}

	public void AddToDict(string key, object value)
	{
		variables[key] = value;
	}

	public void VariableChanged(string name, string value)
	{
		if(name == "movingplat"){
			
			// float realvalue;
			// if (float.TryParse(value, out realvalue)){
			// 	plat.ChangePlatformSpeed(realvalue);
			// }
			// else{
			// 	GD.Print($"ERROR!!! Could not parse '{value}'");
			// }
		}
	}

	public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

	}

	public void EndLevel(bool ghoul)
	{
		LevelFinished = true;
	}
	public void ListBotAdder(string name, string value){
		if(name == "listbot"){
			listbot.PrintList();
			listbot.AddBall(value);
		}
	}
	public void ListBotRemover(string name, string value){
		if(name == "listbot"){
			listbot.PrintList();
			listbot.RemoveBall(value);
		}
	}

	public void ListBotUpdater(string name, int index, string value)
	{
		if(ListBots.ContainsKey(name) && ListBots[name] is ListBot listo){
			listo.UpdateBallz(index, value);
		}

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

	public void BoolAssign(string letter, bool value)
	{
		// if(letter == "A")
		// {
		// 	boolA.booly = value;
		// }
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
		if(command == "tuple"){
			GD.Print("WE GOT THE TUPLE MESSAGE BABEEEEEEY!!!!!!!");
			WaitTuple();
		}
		else if(command == "tuplecont"){
			GD.Print("tuple cont");
			code.Visible = true;
			player.CanMove = true;
			player.CanDoAnything = true;
			code.ExitButtonPressed();
		}
	}

		// tupleBot.AddBall("green");
		// tupleBot.AddBall("white");
		// tupleBot.AddBall("blue");
		// tupleBot.AddBall("yellow");
	public async Task WaitTuple(){
		while(true)
		{
			if(listbot.listeroonie.Count > 3)
			{
				if(listbot.listeroonie[0] == "green" && listbot.listeroonie[1] == "white" && listbot.listeroonie[2] == "blue" && listbot.listeroonie[3] == "yellow")
				{
					GD.Print("The lists now match");
					break; // Exit the loop when the content matches
				}

			}
			await Task.Delay(100); // Check every 100 milliseconds
		}
		GD.Print("THIS CODE DOES IN FACT WORK!!!!!");
		player.CanDoAnything = false;
		player.CanMove = false;
		code.ExitButtonPressed();
		code.Visible=false;
		qwertext.TupleCont();

	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.	public override void _Process(double delta)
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
