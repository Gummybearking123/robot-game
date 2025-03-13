using System.Threading.Tasks.Dataflow;
using Godot;
using System;

public partial class Playground : Node2D
{
		CodeUI code;
		play_r player;
		DialogueBox dialogue;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		code = GetNode<CodeUI>("CodeUI"); //defines canvaslayer
		player = GetNode<play_r>("PLAY-R"); //defines player
		dialogue = GetNode<DialogueBox>("PLAY-R/DialogueBox"); //defines dialoguebox
		GD.Print($"CodeUI: {code}");
		GD.Print($"CharacterBody2D: {player}");
		GD.Print($"DialogueBox: {dialogue}");
		// The code below simply exists to connect the signal to the child node
		code.Connect(nameof(CodeUI.RunnySignalEventHandler), new Callable(this, nameof(SignalReceieved)));
		player.Connect(nameof(play_r.SpeechEventHandler), new Callable(this, nameof(SpeechReceived)));
		//poo poo
	}

	public void SignalReceieved(string message){
		GD.Print($"Sending message: {message} to PLAY-R");	
		player.RunScript();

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
