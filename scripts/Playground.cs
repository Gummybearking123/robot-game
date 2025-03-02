using System.Threading.Tasks.Dataflow;
using Godot;
using System;

public partial class Playground : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CanvasLayer canvas = GetNode<CanvasLayer>("CanvasLayer");
		CharacterBody2D player = GetNode<CharacterBody2D>("PLAY-R");
		GD.Print($"CanvasLayer: {canvas}");
		GD.Print($"CharacterBody2D: {player}");
		// The code below simply exists to connect the signal to the child node
		canvas.Connect(nameof(CanvasLayer.RunSignalEventHandler), new Callable(this, nameof(SignalReceieved)));

	}

	public void SignalReceieved(string message){
		GD.Print($"Parent received: {message}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

}
