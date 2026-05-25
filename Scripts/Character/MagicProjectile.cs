using Godot;
using System;

public partial class MagicProjectile : CharacterBody2D
{
	[Export] private PackedScene Explosion;
	public const float Speed = 300.0f;
	private int Damage = 25;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		Vector2 direction = Vector2.Right;

		velocity.X = direction.X * Speed;

		Velocity = velocity;
		MoveAndSlide();

		var collision = GetLastSlideCollision();
    	if (collision != null)
		{
			var collider = collision.GetCollider();

			if(collider is Enemy enemy)
			{
				enemy.TakeDamage(Damage);
				EmitExplosionParticles();
				CallDeferred("queue_free");
			}
		}
	}

	public void OnScreenExited()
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


}
