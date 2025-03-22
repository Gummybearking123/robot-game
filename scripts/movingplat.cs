using Godot;
using System;

public partial class movingplat : AnimatableBody2D
{
	private bool isHovering = false;
	private AnimationPlayer animplayer;
	private PanelContainer panel;
	public object Speed;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.SetPickable(true); // Enable mouse input detection
		this.MouseEntered += OnMouseEntered;
		this.MouseExited += OnMouseExited;
		panel = GetNode<PanelContainer>("PanelContainer");
		animplayer = GetNode<AnimationPlayer>("AnimationPlayer");
		Speed = animplayer.SpeedScale;
	}

	private void OnMouseEntered(){
		isHovering = true;
		GD.Print("Platform hovered!");
		GD.Print(Speed);
	}

	private void OnMouseExited(){
		isHovering = false;
		GD.Print("Platform hovered!");
	}

	public void ChangePlatformSpeed(float newSpeed)
	{
		animplayer.SpeedScale = newSpeed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(isHovering){
			panel.Visible = true;
		}
		else{
			panel.Visible = false;
		}
	}
}
