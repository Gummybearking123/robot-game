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

public partial class FlagPole : Area2D
{
	[Export] AnimatedSprite2D sprite;
	[Export] CollisionShape2D hitbox;

	[Signal]
	public delegate void LevelEndedEventHandler(bool fool);

	public override void _Ready()
	{
		AddUserSignal(nameof(LevelEndedEventHandler));
		GD.Print("I'm a flagpole (Area2D)");
		sprite.Play("idle");

		// Enable monitoring
		Monitoring = true;
		Monitorable = true;

		// Connect signal
		BodyEntered += _OnBodyEntered;
	}

	private async void _OnBodyEntered(Node2D body)
	{
		GD.Print("Goal Reached!! The Level has Ended!");
		sprite.Play("boing");
		await Task.Delay(TimeSpan.FromSeconds(0.3)); // Wait for 0.3 seconds
		EmitSignal(nameof(LevelEndedEventHandler), true);

	}

	public override void _Process(double delta)
	{
	}
}
