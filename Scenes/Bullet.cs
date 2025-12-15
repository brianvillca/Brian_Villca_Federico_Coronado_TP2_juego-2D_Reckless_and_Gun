using Godot;

public partial class Bullet : Area2D
{
	[Export] public float Speed = 800f;
	private Vector2 _direction = Vector2.Right;
	public int Damage = 25; 

	public override void _Ready()
	{
		// When it isn't visible it deletes the bullet
		GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreenNotifier2D").ScreenExited += () => QueueFree();
		
		// Conectar choque manualmente si no lo hiciste con señales
		BodyEntered += OnBodyEntered;
	}

	// Player calls this method and tells it where should the bullet go
	public void Setup(Vector2 direction)
	{
		_direction = direction;
		// Bullet rotation
		Rotation = _direction.Angle();
	}

	public override void _PhysicsProcess(double delta)
	{
		// Move bullet
		Position += _direction * Speed * (float)delta;
	}

	private void OnBodyEntered(Node body)
	{
		// If the bullet collides with an enemy
		if (body.IsInGroup("Enemies"))
		{
			// body.Call("TakeDamage", Damage); // Example
			QueueFree(); // Destroy bullet
		}
		// If collides with walls (TileMapLayer o StaticBody)
		else if (body is TileMapLayer || body is StaticBody2D)
		{
			QueueFree();
		}
	}
}
