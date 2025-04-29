using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading;
using System.Data;
using System;
using System.Collections;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF
using System.IO;
using System.Linq; // NEEDED FOR REGULAR LISTS
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Godot;

public partial class Playcoin : Area2D
{
	[Export]
	AnimatedSprite2D sprites;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("I'm a coin");
		sprites.Play("coin");
		sprites.Scale = new Vector2(1f, 1f);

		// Connect the body_entehred signal to the _OnBodyEntered method
		BodyEntered += _OnBodyEntered; 
	}

	// This method handles the body_entered signal
	private async void _OnBodyEntered(Node2D body)
	{
		GD.Print("You got a coin. Increase your general coinage!");
		sprites.Scale = new Vector2(0.5f, 0.5f);
		sprites.Play("collect");
		await Task.Delay(TimeSpan.FromSeconds(0.5)); // Wait for 0.6 seconds
		QueueFree();
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
