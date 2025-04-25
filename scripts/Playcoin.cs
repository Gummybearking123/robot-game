using Godot;
using System;

public partial class Playcoin : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("I'm a coin");

		// Connect the body_entehred signal to the _OnBodyEntered method
		BodyEntered += _OnBodyEntered; 
	}

	// This method handles the body_entered signal
	private void _OnBodyEntered(Node2D body)
	{
		GD.Print("You got a coin. Increase your general coinage!");
		QueueFree();
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
