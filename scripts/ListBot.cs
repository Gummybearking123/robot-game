using System.Data;
using System;
using System.Collections;
using System.Collections.Generic; //NEEDED FOR LISTS AND STUFF
using System.IO;
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Godot;

public partial class ListBot : AnimatableBody2D
{
	private bool isHovering = false;
	public List<string> listeroonie = new List<string>();
	private PanelContainer panel;
	private Area2D detect;
	public ListBotContainer container;
	public string output;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.SetPickable(true); // Enable mouse input detection
		detect = GetNode<Area2D>("DetectionArea");
		container = GetNode<ListBotContainer>("ListBotContainer");
		detect.SetPickable(true);
		detect.MouseEntered += OnMouseEntered;
		detect.MouseExited += OnMouseExited;
		panel = GetNode<PanelContainer>("PanelContainer");
		panel.Visible = false;
		

	}

	public void PrintList(){ 
		output = "[ ";
		for (int i = 0; i < listeroonie.Count; i++){
			output += listeroonie[i];
			if (i < listeroonie.Count - 1)
			{
				output += ", ";
			}
		}
		output += "]";
		GD.Print(output);
		container.PrintyDaListy();
		
	}

	public void AddBall(string colour)
	{
		container.Colourz = colour; //Adds the colour to the container
		container.SpawnBall(new Vector2(0,500)); // creates the ball in the first place
		container.Colourz = null;
	}

	public void RemoveBall(string colour)
	{
		container.Colourz = colour; //Adds the colour to the container
		container.DespawnBall(); // creates the ball in the first place
		container.Colourz = null;
	}

	public void UpdateBallz(int index, string value){
		container.UpdateBallColours(index, value);
		GD.Print($"We are now updating the ball at index {index} to have a value of {value}");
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
	}
}
