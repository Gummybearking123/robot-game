using System.Threading;
using Godot;
using System;
using System.Threading.Tasks;

public partial class PlayrText : Node2D
{
	public RichTextLabel dialogue;
	public string fulltext;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		dialogue = GetNode<RichTextLabel>("Dialogue");
	}

	public async Task MakeText(string text, CancellationToken token){
		dialogue.Text = "";
		fulltext = text;
		float appeartime = 0.5f;	// time it takes for each char to appear
		float speed = appeartime / (float)(text.Length - 1);
		foreach(char c in text){
			if(token.IsCancellationRequested){
				break;
			}
			dialogue.Text += c;
			await ToSignal(GetTree().CreateTimer(speed), Godot.Timer.SignalName.Timeout);
		}

		

	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
