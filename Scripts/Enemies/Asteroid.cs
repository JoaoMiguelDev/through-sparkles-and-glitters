using Godot;
using System;

public partial class Asteroid : Enemy
{
	[Export] private AnimationPlayer HitFlashAnim;
	[Export] private Timer SelfDestructTimer;
	// [Export] public PackedScene FloatingPointsScene;
	public const float Speed = 50.0f;
    private const int Damage = 1;
	private bool IsDead = false;
	public override int Health { get; set; } = 150;
	public override int PointsGiven { get; set; } = 50;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		Vector2 direction = Vector2.Left;

		velocity.X = direction.X * Speed;

		Velocity = velocity;
		MoveAndSlide();

		var collision = GetLastSlideCollision();
    	if (collision != null)
		{
			var collider = collision.GetCollider();

			if(collider is Salesia salesia)
			{
				salesia.TakeDamage(Damage);
				CallDeferred("queue_free");
			}
		}
	}

    public override void TakeDamage(int amount)
    {
		HitFlashAnim.Play("hit");
        Health -= amount;
        if (Health <= 0) Die();
    }

    public override void Die()
    {
		if(IsDead) return;

		IsDead = true;
		GameData.Instance.Score += PointsGiven;
		GameData.Instance.EnemiesKilled++;
		DisplayPoints();
		HitFlashAnim.Play("hit");
        CallDeferred("queue_free");
    }

	public void OnScreenEntered()
	{
		SelfDestructTimer.Start();
	}

	public void OnSelfDestructTimerTimeout()
	{
		GD.Print("fui kitado");
		CallDeferred("queue_free");
	}

}
