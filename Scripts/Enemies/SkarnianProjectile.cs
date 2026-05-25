using Godot;
using System;

public partial class SkarnianProjectile : Enemy
{
	[Export] private PackedScene Explosion;
	// [Export] public PackedScene FloatingPointsScene;
	public const float Speed = 25.0f;
	private int Damage = 1;
	private Vector2 Target;
	private Vector2 Direction;
	private bool IsDead = false;
    public override int Health { get; set; } = 25;
    public override int PointsGiven { get; set;} = 10;

    public override void Die()
    {
		if(IsDead) return;

		IsDead = true;
		GameData.Instance.Score += PointsGiven;
		DisplayPoints();
        EmitExplosionParticles();
		CallDeferred("queue_free");
    }

    public override void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health <= 0) Die();
    }

	public void Initialize(Vector2 origin, Vector2 lastKnownPosition)
    {
        GlobalPosition = origin;
        Target = lastKnownPosition;
        Direction = (lastKnownPosition - origin).Normalized();
        Rotation = Direction.Angle();
    }

    public override void _PhysicsProcess(double delta)
	{
		Velocity = Direction * Speed;
        MoveAndSlide();

		var collision = GetLastSlideCollision();
    	if (collision != null)
		{
			var collider = collision.GetCollider();

			if(collider is Salesia salesia)
			{
				salesia.TakeDamage(Damage);
				Die();
			}
		}

	
		MoveAndSlide();
	}

	private void OnScreenExited()
	{
		CallDeferred("queue_free");
	}

	private void EmitExplosionParticles()
	{
		var explosion = Explosion.Instantiate<GpuParticles2D>();
	    GetParent().AddChild(explosion);
	    explosion.GlobalPosition = GlobalPosition;
	    explosion.Emitting = true;
	   
	    explosion.Finished += explosion.QueueFree;  
	}

	// private void DisplayPoints()
	// {
	// 	var FloatingPoints = FloatingPointsScene.Instantiate<FloatingPoints>();
	// 	GetTree().CurrentScene.AddChild(FloatingPoints);
	// 	FloatingPoints.Initialize(PointsGiven, GlobalPosition);
	// }
}
