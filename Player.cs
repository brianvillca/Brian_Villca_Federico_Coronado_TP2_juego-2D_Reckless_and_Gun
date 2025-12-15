using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 300.0f;       // Velocity
	[Export] public float JumpVelocity = -700.0f; // Jump Force (- == up)
	[Export] public float Gravity = 1500.0f;    // Gravity
	[Export] public PackedScene BulletPrefab; 

	// Reference nodes
	private AnimatedSprite2D _legs;
	private AnimatedSprite2D _torso;
	private Node2D _visuals;
	private Marker2D _muzzle;

	// States
	private bool _isDucking = false;
	private bool _isShooting = false;
	private bool _isAimingUp = false;
	
	// Shoot timer
	private double _fireCooldown = 0;

	public override void _Ready()
	{
		_visuals = GetNode<Node2D>("Visuals");
		_legs = _visuals.GetNode<AnimatedSprite2D>("Legs");
		_torso = _visuals.GetNode<AnimatedSprite2D>("Torso");
		_muzzle = _visuals.GetNode<Marker2D>("Muzzle");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity.Y += Gravity * (float)delta;
		}

		// GetAxis returns -1 (left), 1 (right) or 0 (nothing).
		float direction = Input.GetAxis("move_left", "move_right");
		
		bool jumpPressed = Input.IsActionJustPressed("jump");
		bool crouchPressed = Input.IsActionPressed("crouch");
		bool upPressed = Input.IsActionPressed("aim_up");
		_isShooting = Input.IsActionPressed("shoot");

		// logic of states
		// if we're on the floor and press down, we crouch
		if (IsOnFloor() && crouchPressed)
		{
			_isDucking = true;
			_isAimingUp = false; // You can't aim upwards while crouching
			direction = 0;       // You cant move if crouching
		}
		else
		{
			_isDucking = false;
			if (upPressed) _isAimingUp = true;
			else _isAimingUp = false;
		}

		// Movement
		if (direction != 0)
		{
			velocity.X = direction * Speed;
			_visuals.Scale = new Vector2(direction > 0 ? 1 : -1, 1);
		}
		else
		{
			velocity.X = 0; 
		}

		if (jumpPressed && IsOnFloor() && !_isDucking)
		{
			velocity.Y = JumpVelocity;
		}

		if (_isShooting)
		{
			HandleShooting(delta);
		}
		
		if (_fireCooldown > 0) _fireCooldown -= delta;

		Velocity = velocity;
		MoveAndSlide(); 

		UpdateAnimations(direction);
	}

	private void HandleShooting(double delta)
	{
		if (_fireCooldown > 0) return;

		_fireCooldown = 0.2f; // Shoot every 0.2s

		if (BulletPrefab != null)
		{
			// Create bullet
			Node2D bullet = (Node2D)BulletPrefab.Instantiate();
			
			// Position, where the muzzle is
			bullet.GlobalPosition = _muzzle.GlobalPosition;
			
			// Direction depends on visuals
			float dirX = _visuals.Scale.X; 
			Vector2 shootDir = new Vector2(dirX, 0);

			if (_isAimingUp) shootDir = new Vector2(0, -1);
			
			// bullet.Call("Setup", shootDir); 
			
			// Add to the main scene (don't add to player 'cuz it would move with him)
			GetTree().Root.AddChild(bullet);
		}
	}

	private void UpdateAnimations(float direction)
	{
		string torsoAnim = "idle-torso";
		string legsAnim = "idle-legs";

		// Legs
		if (!IsOnFloor())
		{
			legsAnim = "jump-legs";
		}
		else if (_isDucking)
		{
			legsAnim = "duck-legs"; 
		}
		else if (direction != 0)
		{
			legsAnim = "run-legs";
		}
		else
		{
			legsAnim = "idle-legs";
		}

		// Torso
		if (_isDucking)
		{
			if (_isShooting) torsoAnim = "duck-shoot-torso";
			else torsoAnim = "duck-torso";
		}
		else if (_isAimingUp)
		{
			 if (_isShooting) torsoAnim = "shoot-up-torso";
			 else torsoAnim = "up-torso";
		}
		else if (_isShooting)
		{
			 torsoAnim = "shoot-torso";
		}
		else if (!IsOnFloor()) 
		{
			 torsoAnim = "jump-torso";
		}
		else if (direction != 0)
		{
			 torsoAnim = "run-torso";
		}
		
		// Apply animations
		if (_legs.SpriteFrames.HasAnimation(legsAnim)) _legs.Play(legsAnim);
		if (_torso.SpriteFrames.HasAnimation(torsoAnim)) _torso.Play(torsoAnim);
	}
}
