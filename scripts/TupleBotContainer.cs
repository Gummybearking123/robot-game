using System.Threading.Tasks.Dataflow;
using Godot;
using System;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF

public partial class TupleBotContainer : Node2D
{
	PackedScene Baller;
	private int ballCount = 0;
	private float spacing = 30f;
	public string Colourz;
	private const int capacity = 5;

	// Tuple: (colour, ball instance)
	private List<(string colour, BallIcon ball)> ballTuples = new();
	[Export] public PackedScene BallScene;

	public override void _Ready()
	{
		Baller = (PackedScene)ResourceLoader.Load("res://scenes/ball_icon.tscn");
	}

	public void SpawnBall(Vector2 position)
	{
		if (Baller == null)
		{
			GD.Print("I AIN'T GOT NOBOOOOOOOODY!!!");
			return;
		}
		if (ballTuples.Count >= capacity)
		{
			GD.Print("We Ain't got the space for that mate");
			return;
		}

		BallIcon ball = (BallIcon)Baller.Instantiate();
		AddChild(ball);
		ball.GlobalPosition = position;
		ball.Colouring(Colourz);
		ballTuples.Add((Colourz, ball));
		UpdateBallPositions();
		GD.Print("YOU GOT BALLZ!!!!");
		ballCount++;
	}

	public void PrintyDaTuplez()
	{
		string output = "[ ";
		for (int i = 0; i < ballTuples.Count; i++)
		{
			output += $"({ballTuples[i].colour}, {ballTuples[i].ball})";
			if (i < ballTuples.Count - 1)
			{
				output += ", ";
			}
		}
		output += " ]";
		GD.Print(output);
	}

	public void DespawnBall()
	{
		for (int i = ballTuples.Count - 1; i >= 0; i--)
		{
			if (ballTuples[i].colour == Colourz)
			{
				BallIcon deadball = ballTuples[i].ball;
				ballTuples.RemoveAt(i);
				deadball.QueueFree();
				UpdateBallPositions();
				GD.Print("The Ball is now dead");
				return;
			}
		}
		GD.Print("Something has gone horribly wrong?!!?!");
	}

	public void UpdateBallColours(int index, string newColour)
	{
		var (oldColour, ball) = ballTuples[index];
		GD.Print($"Colour {newColour} will now be given to ball at index {index}");
		ball.Colouring(newColour);
		ballTuples[index] = (newColour, ball); // Update the tuple
	}

	private void UpdateBallPositions()
	{
		for (int i = 0; i < ballTuples.Count; i++)
		{
			Vector2 localOffset = new Vector2(i * spacing - 60, 40);
			ballTuples[i].ball.Position = localOffset;
		}
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
