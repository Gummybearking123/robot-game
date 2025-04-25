using System.Threading.Tasks.Dataflow;
using Godot;
using System;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF

public partial class ListBotContainer : Node2D
{
	PackedScene Baller; // this will be what references the ball
	private int ballCount = 0; // Keeps track of how many balls have been spawned
	private float spacing = 30f; // Adjust this value to control spacing between balls
	public string Colourz;
	private const int capacity = 5;

	public List<string> copylist = new List<string>();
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
		ball.GlobalPosition = position;
		ballList.Add(ball);
		ball.Colouring(Colourz);
		UpdateBallPositions();
		GD.Print("YOU GOT BALLZ!!!!");
		ballCount++; // Increase count for next spawn
	}

	public void PrintyDaListy()
	{
		string output = "[ ";
		for (int i = 0; i < ballList.Count; i++){
			output += ballList[i];
			if (i < ballList.Count - 1)
			{
				output += ", ";
			}
		}
		output += "]";
		GD.Print(output);
	}

	public void DespawnBall(){
		for (int i = ballList.Count - 1; i >= 0; i--){ // Makes sure to remove the most recent ball
			//checks to see if the ball in target position has the colour its looking for
			if(ballList[i].colouroftheball == Colourz)
			{
				//the ball at the correct position can now be referenced as deadball
				BallIcon deadball = ballList[i];
				ballList.RemoveAt(i);
				deadball.QueueFree();
				UpdateBallPositions();
				GD.Print("The Ball is now dead");
				return; 
			}
		}
		GD.Print("Something has gone horribly wrong?!!?!");
	}

	public void UpdateBallColours(int index, string colour)
	{
		BallIcon updatedball = ballList[index];
		GD.Print($"Colour {colour} will now be given to ball at index {index}");
		updatedball.Colouring(colour);
	}

	private void UpdateBallPositions(){
		for (int i = 0; i < ballList.Count; i++)
		{
			Vector2 localOffset = new Vector2(i * spacing - 60, 40);
			ballList[i].Position = localOffset;
		}

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
