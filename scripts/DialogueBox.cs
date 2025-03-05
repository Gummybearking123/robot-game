using Godot;
using System;
using System.Threading.Tasks;

public partial class DialogueBox : CanvasLayer
{

	private NinePatchRect rect;
	private RichTextLabel dialogue;
	private Node2D contentNode; // Add a Node2D to hold the content
	string fulltext; // the string containing all the text
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		contentNode = GetNode<Node2D>("ContentNode"); // Get the content Node2D
		rect = GetNode<NinePatchRect>("Rectangle");
		dialogue = GetNode<RichTextLabel>("Rectangle/Dialogue");
	}

	public async Task MakeText(string text){
		dialogue.Text = "";
		fulltext = text;
		float appeartime = 0.5f;	// time it takes for each char to appear
		float speed = appeartime / (float)(text.Length - 1);
		foreach(char c in text){
			dialogue.Text += c;
			ResizeRect(dialogue.Text);
			await ToSignal(GetTree().CreateTimer(speed), Timer.SignalName.Timeout);
		}

		

	}
	private void ResizeRect(string text){ // This will resize the text button in case there is that much text
		if (rect != null && dialogue != null){
			//gets the smallest rectangle from RichTextLabel
			Vector2 newSize = dialogue.GetMinimumSize();
			int textsize = text.Length;
			float paddingX = 275; // Can be adjusted further
			float paddingY = 55; // Can be adjusted further
			if(textsize >= 5){
				//This should add some padding
				paddingX += (textsize * 3) / 2;

				//Set the size of the rectangle
				rect.Size = new Vector2(newSize.X + paddingX, newSize.Y + paddingY);
				dialogue.Position = new Vector2(paddingX / 5, paddingY / 3);

				dialogue.QueueRedraw(); // Force redraw
				rect.QueueRedraw();
			}
			else{
				rect.Size = new Vector2(newSize.X + paddingX, newSize.Y + paddingY);
				dialogue.Position = new Vector2(paddingX / 5, paddingY / 3);
			}

		}
	}

	public void SetGlobalPosition(Vector2 position)
	{
		if (contentNode != null)
		{
			contentNode.GlobalPosition = position;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
