using Godot;
using System;

public partial class BallIcon : Node2D
{
	private AnimatedSprite2D Sprites;
	public string colouroftheball = null;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Sprites = GetNode<AnimatedSprite2D>("Sprites");
	}

	public void Colouring(string colour){
		if(Sprites.SpriteFrames.HasAnimation(colour)){
			Sprites.Play(colour);
			colouroftheball = colour;
		}
		else{
			GD.Print("THIS AIN'T NO COLOUR!!!!!");
		}
		// try{
		// 	Sprites.Play
		// }
		// catch{
		// 	GD.Print("Invalid Colour Selected"); // colour player entered was a no go.
		// }

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
