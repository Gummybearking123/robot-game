using Godot;
using System;

public partial class BotBarria : AnimatableBody2D
{
	[Export] AnimatedSprite2D sprite;
	[Export] CollisionShape2D hitbox;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

	}

	public virtual void OpenSesame()
	{
		sprite.Play("disabled");
		hitbox.Disabled = true;


	}
	
	public virtual void CloseSesame()
	{
		sprite.Play("active");
		hitbox.Disabled = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
		
	}
}
