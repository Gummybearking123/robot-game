using Godot;
using System;

public partial class play_r : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float Gravity = 980.0f; // Adjust based on your game
	public const float CoyoteTime = 0.15f; // 100ms of coyote time

	private float _coyoteTimer = 0.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Handle gravity
		if (!IsOnFloor())
		{
			_coyoteTimer -= (float)delta; // Start counting down coyote time
			velocity.Y += Gravity * (float)delta;
		}
		else
		{
			_coyoteTimer = CoyoteTime; // Reset coyote time when on the floor
		}

		// Handle Jump (including coyote time)
		if (Input.IsActionJustPressed("ui_accept") && _coyoteTimer > 0)
		{
			velocity.Y = JumpVelocity;
			_coyoteTimer = 0; // Reset coyote timer after jumping
		}

		// Handle movement
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
