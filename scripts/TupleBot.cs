using System.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Godot;

public partial class TupleBot : AnimatableBody2D
{
	private bool isHovering = false;
	public List<string> tuplovania = new List<string>();
	private PanelContainer panel;
	private Area2D detect;
	public TupleBotContainer container; // Notice: now using TupleBotContainer
	public string output;

	public override void _Ready()
	{
		this.SetPickable(true);
		detect = GetNode<Area2D>("DetectionArea");
		container = GetNode<TupleBotContainer>("TupleBotContainer"); // Adjust node name in scene too!
		detect.SetPickable(true);
		detect.MouseEntered += OnMouseEntered;
		detect.MouseExited += OnMouseExited;
		panel = GetNode<PanelContainer>("PanelContainer");
		panel.Visible = false;
	}

	public void PrintTuplez()
	{
		output = "[ ";
		for (int i = 0; i < tuplovania.Count; i++)
		{
			output += tuplovania[i];
			if (i < tuplovania.Count - 1)
			{
				output += ", ";
			}
		}
		output += "]";
		GD.Print(output);
		container.PrintyDaTuplez();
	}

	public void AddBall(string colour)
	{
		tuplovania.Add(colour);
		container.Colourz = colour;
		container.SpawnBall(new Vector2(0, 500));
		container.Colourz = null;
	}

	public void RemoveBall(string colour)
	{
		container.Colourz = colour;
		container.DespawnBall();
		container.Colourz = null;
	}

	public void UpdateBallz(int index, string value)
	{
		container.UpdateBallColours(index, value);
		GD.Print($"We are now updating the ball at index {index} to have a value of {value}");
	}

	private void OnMouseEntered()
	{
		isHovering = true;
		panel.Visible = true;
	}

	private void OnMouseExited()
	{
		isHovering = false;
		panel.Visible = false;
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
