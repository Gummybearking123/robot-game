using System.Reflection.Metadata;
using Godot;
using System;

public partial class BoolBotA : AnimatableBody2D
{
	[Export] private Area2D detect;
	[Export] public PanelContainer panel;

	[Export] public AnimatedSprite2D sprite;

	public bool booly = false;
	private bool isHovering = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.SetPickable(true); // Enable mouse input detection
		detect.SetPickable(true);
		detect.MouseEntered += OnMouseEntered;
		detect.MouseExited += OnMouseExited;
		panel.Visible = false;		
	}

	private void TrueDat(){
		sprite.Play("true");
	}

	private void NahThatsFalse(){
		sprite.Play("false");
	}

	private void OnMouseEntered(){
		isHovering = true;
		panel.Visible = true;
	}

	private void OnMouseExited(){
		isHovering = false;
		panel.Visible = false;

	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (booly)
		{
			if (sprite.Animation != "true") // Avoid repeating the same animation
				TrueDat();
		}
		else
		{
			if (sprite.Animation != "false")
				NahThatsFalse();
		}
	}
}
