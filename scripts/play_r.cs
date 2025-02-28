using System;
using System.IO;
using System.Threading.Tasks.Dataflow;
using Godot;

public partial class play_r : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f; 
	public const float CoyoteTime = 0.15f; // 150ms of coyote time
	private GDScript _loadedscript;
	private float _coyoteTimer = 0.0f;
	
	public override void _Ready()
	{
		// Find the CanvasLayer node and connect the signal
		CanvasLayer canvasLayer = GetNode<CanvasLayer>("res://scenes/canvas_layer.tscn");
		if (canvasLayer != null)
		{
			canvasLayer.Connect("RunScriptRequested", Callable.From(RunScript));
			GD.Print("Connected to RunScriptRequested signal.");
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Apply gravity
		if (!IsOnFloor())
		{
			_coyoteTimer -= (float)delta; // Countdown coyote time
			velocity.Y += Gravity * (float)delta;
		}
		else
		{
			_coyoteTimer = CoyoteTime; // Reset coyote time when on the floor
		}

		// Handle jump with coyote time
		if (Input.IsActionJustPressed("ui_accept") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0; // Disable coyote time after jump
		}

		// Handle movement
		float direction = Input.GetAxis("ui_left", "ui_right");
		if (direction != 0)
		{
			velocity.X = direction * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			
		}

		Velocity = velocity;
		MoveAndSlide();

		// try running output.gd script
		if (Input.IsActionJustPressed("run_script")){
			RunScript();
		}
	}
	public void RunScript() // runs the method known as runscript
	{
		GD.Print("RunScript() called in play_r!");
		string savedScript = "res://scripts/output.gd"; // saves the script of the player's input as a string
		if(!File.Exists(savedScript)){
			GD.PrintErr("PLAY-R cannot find saved script: " + savedScript);
			return;
		}
		_loadedscript = GD.Load<GDScript>(savedScript); //loads the script "dynamically" 
		if(_loadedscript == null){
			GD.PrintErr("PLAY-R FAILED TO LOAD SCRIPT");
			return;
		}

		Node scriptInstance = new Node();
		scriptInstance.SetScript(_loadedscript);
		AddChild(scriptInstance); //add the script after creating the instance of it.

		if(scriptInstance.HasMethod("_run")) //checks to see if the output script has the run method which it needs to tell the player character what it needs to do
		{
			scriptInstance.Call("_run",this);
		}
		else{
			GD.PrintErr("Script does not contain the run function");
		}
	} 
}
