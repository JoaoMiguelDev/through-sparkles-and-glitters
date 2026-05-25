using Godot;
using System;

public partial class Salesia : CharacterBody2D
{
	[Signal] public delegate void HealthChangedEventHandler(int current, int max);
	[Signal] public delegate void StarChangedEventHandler(int current, int max);
	[Signal] public delegate void DiedEventHandler();
	[Export] public PackedScene MagicProjectileScene;
	[Export] private AnimatedSprite2D Animation;
	[Export] private Marker2D ProjectileSpawn;
	[Export] private Timer ShootTimer;
	[Export] private AnimationPlayer HitFlashAnim;
	[Export] private ForceBubble forceBubble;
	private bool CanShoot = true;
	private bool IsDead = false;
	private bool CanBubble = true;
	
	//Health variables
	private const int MaxHealth = 3;
	private int _health = 3;
	public int Health
	{
    	get => _health;
    	private set
    	{
        	_health = Mathf.Clamp(value, 0, MaxHealth);
        	EmitSignal(SignalName.HealthChanged, _health, MaxHealth);
        	if (_health == 0)
			{
				EmitSignal(SignalName.Died);
				Die();
			} 
    	}
	}

	//Star variables
	private const int MaxStar = 3;
	private int _star = 3;
	public int Star
	{
		get => _star;
		private set
		{
			_star = Mathf.Clamp(value, 0, MaxStar);
			EmitSignal(SignalName.StarChanged, _star, MaxStar);
		}
	}

	//Misc
	public const float Speed = 100.0f;
	private string CurrentAnimation = "idle";

	public override void _PhysicsProcess(double delta)
	{
		if (!IsDead)
		{
		Vector2 velocity = Velocity;

		Vector2 direction = Input.GetVector("left", "right", "up", "down");
		if (direction != Vector2.Zero)
		{
			velocity = direction.Normalized() * Speed;
			PlayAnimation("idle");
		}
		else
		{
			velocity = Vector2.Zero;
			PlayAnimation("idle");
		}

		if (Input.IsActionPressed("shoot"))
		{
			Shoot();
		}

		if (Input.IsActionJustPressed("shield"))
		{
			CreateBubble();
		}		

		Velocity = velocity;
		MoveAndSlide();			
		}
	}

	private void Shoot()
	{
		PlayAnimation("shoot");
		if (CanShoot)
		{
			CanShoot = false;
			ShootTimer.Start();
			var projectile = MagicProjectileScene.Instantiate<MagicProjectile>();
			GetTree().CurrentScene.AddChild(projectile);
			projectile.GlobalPosition = ProjectileSpawn.GlobalPosition;
		}

	}

	private void PlayAnimation(string animationName)
    {
        if (CurrentAnimation != animationName)
        {
            Animation.Play(animationName);
            CurrentAnimation = animationName;
        }
    }

	private void _on_shoot_timer_timeout()
	{
		CanShoot = true;
	}

	public void TakeDamage(int amount)
	{
		HitFlashAnim.Play("hit");
        Health -= amount;
	}

	public void Die()
    {
		IsDead = true;
    }

	private void CreateBubble()
	{
		if(Star > 0 && !forceBubble.Activated)
		{
			Star--;
			forceBubble.ActivateBubble();
		}
	}
}
