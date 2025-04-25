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

public partial class Playground : Node2D
{
		CodeUI code;
		play_r player;
		PlayrText dialogue;
		ErrorText failure;
		ListBot listbot;
		private Dictionary<string, ListBot> ListBots = new Dictionary<string, ListBot>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		code = GetNode<CodeUI>("CodeUI"); //defines canvaslayer
		player = GetNode<play_r>("PLAY-R"); //defines player
		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); //defines PlayrText
		failure = GetNode<ErrorText>("PLAY-R/ErrorText"); //defines Err rorText
		listbot = GetNode<ListBot>("ListBot"); // Well, what do YOU think this defines?
		GD.Print($"CodeUI: {code}");
		GD.Print($"CharacterBody2D: {player}");
		GD.Print($"PlayrText: {dialogue}");
		// The code below simply exists to connect the signal to the child node
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		player.Connect(nameof(play_r.ErrorEventHandler), new Callable(this, nameof(ErrorReceived)));
		player.Connect(nameof(play_r.ListBotAddBallEventHandler), new Callable(this, nameof(ListBotAdder)));
		player.Connect(nameof(play_r.ListBotRemoveBallEventHandler), new Callable(this, nameof(ListBotRemover)));
		player.Connect(nameof(play_r.ListBotUpdateBallEventHandler), new Callable(this, nameof(ListBotUpdater)));
		ListBots.Add("listbot", listbot);
		player.SetVariable("listbot", listbot.listeroonie);
		//poo poo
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

	public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

	}
	public void CanPlayerCode(bool canthey)
	{
		GD.Print("WE RECEIVED IT!!!!!");
		GD.Print($"canthey value: {canthey}"); //added for debugging.
		player.CanDoAnything = canthey; //use PLAY-R ain't doin nuthin!
		player.Velocity = Vector2.Zero; // Stop all movement immediately.
		player.MoveAndSlide(); // Apply the stopped velocity to prevent sliding.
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
	}

}
