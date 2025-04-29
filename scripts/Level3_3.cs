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

public partial class Level3_3 : Node2D
{
	[Export]	CodeUI code;
	[Export]	play_r player;
	[Export]	PlayrText dialogue;
	[Export]	ErrorText failure;
	[Export]	Qwerty qwerty;
	[Export]	QwertyText qwertext;
	[Export]	BoolBotA boolA;
	[Export]	BoolBotA boolB;
	[Export] 	BoolBotA boolC;
	[Export]	Arrow awwow;
	[Export]	movingplat plat;
	
	[Export]	movingplat plat2;

	[Export] BotBarria barria1;
	[Export] BotBarria barria2;
	[Export] BotBarria barria3;
	[Export]	ListBot listbot;
	[Export]	TupleBot tupleBot;
	[Export] 	FlagPole flagpole;
	[Export]	LevelComplete lvlcomplete;
	private bool FirstTime = true;
	private bool LevelFinished = false;
	private bool GameEnded = false;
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
		player.Connect(nameof(play_r.VariableUpdatedEventHandler), new Callable(this, nameof(VariableChanged)));
		player.Connect(nameof(play_r.BoolChangeEventHandler), new Callable(this, nameof(BoolAssign)));
		player.Connect(nameof(play_r.ListBotAddBallEventHandler), new Callable(this, nameof(ListBotAdder)));
		player.Connect(nameof(play_r.ListBotRemoveBallEventHandler), new Callable(this, nameof(ListBotRemover)));
		player.Connect(nameof(play_r.ListBotUpdateBallEventHandler), new Callable(this, nameof(ListBotUpdater)));
		qwertext.Connect(nameof(QwertyText.AwaitCommandsEventHandler), new Callable(this, nameof(ReceivedTextCommand)));
		flagpole.Connect(nameof(FlagPole.LevelEndedEventHandler), new Callable(this, nameof(EndLevel)));
		lvlcomplete.Visible = false;
		lvlcomplete.level = "3_2";
		boolB.booly = true;
		boolC.booly = true;
		player.SetVariable("bool A", boolA.booly);
		player.SetVariable("bool B", boolB.booly);
		player.SetVariable("bool C", boolC.booly);
		player.SetVariable("movingplat", plat.Speed);
		player.SetVariable("movingplat2", plat2.Speed);
		ListBots.Add("listbot", listbot);
		listbot.AddBall("pink");
		listbot.listeroonie.Add("pink");
		player.SetVariable("listbot", listbot.listeroonie); // adds this listbot to the player's dictionary
		tupleBot.AddBall("red");
		tupleBot.AddBall("orange");
		tupleBot.AddBall("yellow");
		tupleBot.AddBall("green");
		tupleBot.AddBall("blue");
		player.SetVariable("tuplebot",tupleBot.tuplovania); // adds this tuplebot to the player's dictionary
		// if(FirstTime)
		// {
		// 	FirstTime = false;
		// 	GD.Print("FirstTime has been set to false!!!");
		// 	player.CanMove = false;
		// 	code.Visible = false;
		// 	player.CanDoAnything = false;
		// 	qwerty.BoolTutorial();
		// }
	}

		public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

	}

	public void EndLevel(bool ghoul)
	{
		LevelFinished = true;
	}
	public void BoolAssign(string letter, bool value)
	{
		// sets the booleans to what the player inputted
		if(letter == "A")
		{
			boolA.booly = value;
		}
		else if(letter == "B")
		{
			boolB.booly = value;
		}
		else{
			boolC.booly = value;
		}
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
		else if(name == "movingplat2"){
			
			float realvalue;
			if (float.TryParse(value, out realvalue)){
				plat2.ChangePlatformSpeed(realvalue);
			}
			else{
				GD.Print($"ERROR!!! Could not parse '{value}'");
			}
		}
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
		code.PlayerCanCode = true;
		code.Visible = true;
		GD.Print("IT WENT THROUGH!!!!!! ITS COOOOMING HOME!!!!!!");
		player.CanDoAnything = true;
		if(command == "print"){
			GD.Print("Wait for User to input print");
		}
		else if(command == "boolstart"){
			GD.Print("WAITING FOR THE USER TO CONTINUE THE SCENE!!!");
			WaitBool();
		}
		else if(command == "boolcont")
		{
			GD.Print("WE ARE FINISHING THE CUTSCENE");
			code.PlayerCanCode = true;
			code.Visible = true;
			player.CanDoAnything = true;
			player.CanMove = true;


		}
	}

	public async Task WaitBool()
	{
		while (true)
		{
			if (boolA.booly)
			{
				GD.Print("The bool is being waited for");
				break; // Exit the loop when the content matches
			}
			await Task.Delay(100); // Check every 100 milliseconds
		}
		GD.Print("THE BOOL IS TRUE, FOOL!!!");
		code.Visible = false;
		player.CanDoAnything = false;
		qwerty.BoolTutorialCont();
		barria1.OpenSesame();
	}

	private void firstGate()
	{
		// checks if both Bool A and B are true
		if (boolA.booly && !boolB.booly)
		{
			//then open the gate
			barria1.OpenSesame();
		}
		// otherwise close the gate
		else{
			barria1.CloseSesame();
		}
	}

	private void secondGate()
	{
		// checks if both Bool A and B are true
		if (!(boolA.booly || boolC.booly))
		{
			//then open the gate
			barria2.OpenSesame();
		}
		// otherwise close the gate
		else{
			barria2.CloseSesame();
		}
	}

	private void thirdGate()
	{
		bool areListsEqual = false;

		if (listbot.listeroonie != null && tupleBot.tuplovania != null && listbot.listeroonie.Count == tupleBot.tuplovania.Count)
		{
			areListsEqual = true;
			for (int i = 0; i < listbot.listeroonie.Count; i++)
			{
				if (!listbot.listeroonie[i].Equals(tupleBot.tuplovania[i]))
				{
					areListsEqual = false;
					break;
				}
			}
		}

		if (areListsEqual)
		{
			barria3.OpenSesame();
		}
		else
		{
			barria3.CloseSesame();
		}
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
		firstGate();
		secondGate();
		thirdGate();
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
