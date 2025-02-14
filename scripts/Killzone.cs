using Godot;
using System;

public partial class Killzone : Area2D
{
	private Timer _timer;

	public override void _Ready()
	{
		_timer = GetNode<Timer>("Timer");
		Connect("body_entered", new Callable(this, nameof(OnBodyEntered)));
		_timer.Timeout += OnTimerTimeout;
	}

	private void OnBodyEntered(Node2D body)
	{
		GD.Print("You are supa dupa died"); // Replace with function body.
		_timer.Start();
	}

	private void OnTimerTimeout()
	{
		GetTree().ReloadCurrentScene();
	}
}
