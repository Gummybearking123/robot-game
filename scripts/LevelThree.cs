using Godot;
using System;

public partial class LevelThree : Node2D
{
	[Export] public int WORK = 10;
	[Export]	CodeUI code;
	[Export]	play_r player;
	[Export]	PlayrText dialogue;
	[Export]	ErrorText failure;
	[Export]	Qwerty qwerty;
	[Export]	QwertyText qwertext;
	[Export]	BoolBotA boolA;
	private bool FirstTime = true;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); //defines PlayrText
		failure = GetNode<ErrorText>("PLAY-R/ErrorText"); //defines Err rorText
		qwertext = GetNode<QwertyText>("QWERTY/QwertyText");
		GD.Print($"QwertyText: {qwertext}");
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		player.Connect(nameof(play_r.ErrorEventHandler), new Callable(this, nameof(ErrorReceived)));
		player.Connect(nameof(play_r.BoolChangeEventHandler), new Callable(this, nameof(BoolAssign)));
		player.SetVariable("bool A", boolA.booly);
		if(FirstTime)
		{
			FirstTime = false;
			GD.Print("FirstTime has been set to false!!!");
			player.CanMove = false;
			code.Visible = false;
			player.CanDoAnything = false;
			qwerty.BoolTutorial();
		}
	}

		public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

	}

	public void BoolAssign(string letter, bool value)
	{
		if(letter == "A")
		{
			boolA.booly = value;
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

	public void SpeechReceived(string text){
		GD.Print("Received Speech!!");
		dialogue.MakeText(text);

	}

	public void ErrorReceived(string text){
		GD.Print("Received Error!!");
		failure.MakeText(text);

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
