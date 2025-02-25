using Godot;

public partial class play_r : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f; 
	public const float CoyoteTime = 0.15f; // 150ms of coyote time

	private float _coyoteTimer = 0.0f;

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
	}
}
