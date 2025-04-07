using Godot;
using System;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF

public partial class ListBotContainer : CharacterBody2D
{
	PackedScene Baller; // this will be what references the ball
	private int ballCount = 0; // Keeps track of how many balls have been spawned
	private float spacing = 20f; // Adjust this value to control spacing between balls
	public string Colourz;
	private const int capacity = 5;
	private List<BallIcon> ballList = new();
	[Export] public PackedScene BallScene;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Baller = (PackedScene)ResourceLoader.Load("res://scenes/ball_icon.tscn");
	}

	public void SpawnBall(Vector2 position)
	{
		if(Baller == null)
		{
			GD.Print("I AIN'T GOT NOBOOOOOOOODY!!!");
			return;

		}
		if(ballList.Count >= capacity){
			GD.Print("We Ain't got the space for that mate");
			return;
		}
		BallIcon ball = (BallIcon)Baller.Instantiate();
		AddChild(ball);
		ball.GlobalPosition = GlobalPosition + new Vector2(-60, 50);
		ballList.Add(ball);
		ball.Colouring(Colourz);
		UpdateBallPositions();
		GD.Print("YOU GOT BALLZ!!!!");
		ballCount++; // Increase count for next spawn
	}

	private void UpdateBallPositions(){
		float space = 40f; // this is the space between the balls
		for (int i = 0; i < ballList.Count; i++)
		{
			Vector2 localOffset = new Vector2(i * spacing, 0);
			ballList[i].Position = localOffset;
		}

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
