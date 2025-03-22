using System.Threading.Tasks.Dataflow;
using Godot;
using System;

public partial class Playground : Node2D
{
		CodeUI code;
		play_r player;
		PlayrText dialogue;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		code = GetNode<CodeUI>("CodeUI"); //defines canvaslayer
		player = GetNode<play_r>("PLAY-R"); //defines player
		dialogue = GetNode<PlayrText>("PLAY-R/PlayrText"); //defines PlayrText
		GD.Print($"CodeUI: {code}");
		GD.Print($"CharacterBody2D: {player}");
		GD.Print($"PlayrText: {dialogue}");
		// The code below simply exists to connect the signal to the child node
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		code.Connect(nameof(CodeUI.PlayerMoveEventHandler), new Callable(this, nameof(CanPlayerCode)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		//poo poo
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
		dialogue.MakeText(text);

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

}
