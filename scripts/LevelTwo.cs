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

public partial class LevelTwo : Node2D
{
	[Export]	CodeUI code;
	[Export]	play_r player;
	PlayrText dialogue;
	ErrorText failure;
	[Export]	Qwerty qwerty;
	QwertyText qwertext;
	[Export] 	ListBot listbot;
	[Export]	Arrow arrowhead;
	[Export] FlagPole flagpole;
	[Export] LevelComplete lvlcomplete;
	private bool FirstTime = true;

	private bool LevelFinished = false;
	private bool GameEnded = false;
	private Dictionary<string, ListBot> ListBots = new Dictionary<string, ListBot>();
	private Dictionary<string, Action<string>> sceneHandler;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); // defines PlayrText
		failure = GetNode<ErrorText>("PLAY-R/ErrorText"); // defines ErrorText
		qwertext = GetNode<QwertyText>("QWERTY/QwertyText"); // defines QwertyText
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		player.Connect(nameof(play_r.ErrorEventHandler), new Callable(this, nameof(ErrorReceived)));
		player.Connect(nameof(play_r.ListBotAddBallEventHandler), new Callable(this, nameof(ListBotAdder)));
		player.Connect(nameof(play_r.ListBotRemoveBallEventHandler), new Callable(this, nameof(ListBotRemover)));
		player.Connect(nameof(play_r.ListBotUpdateBallEventHandler), new Callable(this, nameof(ListBotUpdater)));
		qwertext.Connect(nameof(QwertyText.AwaitCommandsEventHandler), new Callable(this, nameof(ReceivedTextCommand)));
		flagpole.Connect(nameof(FlagPole.LevelEndedEventHandler), new Callable(this, nameof(EndLevel)));
		lvlcomplete.Visible = false;
		lvlcomplete.level = "2_1";
		ListBots.Add("listbot", listbot);
		player.SetVariable("listbot", listbot.listeroonie); // adds this listbot to the player's dictionary
		if(FirstTime)
		{
			FirstTime = false;
			GD.Print("FirstTime has been set to false!!!");
			player.CanMove = false;
			code.Visible = false;
			player.CanDoAnything = false;
			qwerty.ListTutorial();
			arrowhead.Visible = false;
		}
	}
	public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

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
		GD.Print("IT WENT THROUGH!!!!!! ITS COOOOMING HOME!!!!!!");
		player.CanDoAnything = true;
		if(command == "print"){
			GD.Print("Wait for User to input print");
		}
		if(command == "listintro"){
			arrowhead.Visible = true;
			player.CanDoAnything = false;
			code.PlayerCanCode = false;
			qwerty.ListContinue();

		}
		else if(command == "listcont")
		{
			GD.Print("Waiting for the new colours");
			code.PlayerCanCode = true;
			code.Visible = true;
			WaitList();
		}
		else if(command == "listfill")
		{
			GD.Print("Wait for the list to be filled");
			code.PlayerCanCode = true;
			code.Visible = true;
			WaitListFill() ;
		}
		else if(command == "listfull")
		{
			GD.Print("Wait for the list to empty");
			code.PlayerCanCode = true;
			code.Visible = true;
			code.ExitButtonPressed();
			WaitListFull() ;
		}
		else if(command == "listend")
		{
			GD.Print("This part of the level is now over");
			code.ExitButtonPressed();
			player.CanDoAnything = true;
			player.CanMove = true;
			code.PlayerCanCode = true;
			code.Visible = true;

		}
	}


	public void EndLevel(bool ghoul)
	{
		LevelFinished = true;
	}
	public async Task WaitList(){
		while(true){
			if(listbot.listeroonie.Count > 0)
			{
				GD.Print("Value added to listbot");
				break;
			}
			await Task.Delay(100); // Every 100 milliseconds
		}
		code.Visible = false;
		arrowhead.Visible = false;
		player.CanDoAnything = false;
		qwerty.ListFill();
	}

	public async Task WaitListFill(){
		while(true){
			if(listbot.listeroonie.Count == 5)
			{
				GD.Print("Listbot now full");
				break;
			}
			await Task.Delay(100); // Every 100 milliseconds
		}
		code.Visible = false;
		arrowhead.Visible = false;
		player.CanDoAnything = false;
		qwerty.ListFull();
	}
	public async Task WaitListFull(){
		while(true){
			if(listbot.listeroonie.Count < 5)
			{
				GD.Print("PLAY-R removed a colour");
				break;
				
			}
			await Task.Delay(100); // Every 100 milliseconds
		}
		code.Visible = false;
		arrowhead.Visible = false;
		player.CanDoAnything = false;
		qwerty.ListEnd();
	}
	
	public void SpeechReceived(string text){
		GD.Print("Received Speech!!");

	}

	public void ErrorReceived(string text){
		GD.Print("Received Error!!");
		dialogue.Visible = false;

	}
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
