using Godot;
using System;
using System.Diagnostics;

public partial class Skarnian : Enemy
{
	[Export] public Godot.Collections.Array<Marker2D> Positions { get; set; } = new();
	[Export] private VisibleOnScreenNotifier2D visibleOnScreenNotifier2D;
	[Export] private AnimationPlayer HitFlashAnim;
	[Export] private AnimatedSprite2D Animation;
	[Export] private CpuParticles2D FloatParticles;
	[Export] private GpuParticles2D ShootParticles;
	[Export] public PackedScene SkarnianProjectileScene;
	[Export] private Marker2D ProjectileSpawn;
	[Export] private Timer ShootTimer;
	private bool CanShoot = true;
	private bool IsDead = false;
	private float Speed = 50.0f;
	public override int Health { get; set; } = 75;
	public override int PointsGiven { get; set; } = 100;

	//Animation constants
	private const string AnimationIdle = "idle";
	private const string AnimationShoot = "shoot";
	

	private enum States
	{
		Floating,
		Shooting
	}

	private string CurrentAnimation = "";
	private States CurrentState = States.Floating;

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

    public override void TakeDamage(int amount)
    {
		HitFlashAnim.Play("hit");
        Health -= amount;
        if (Health <= 0) Die();
    }

    public override void _PhysicsProcess(double delta)
	{
		switch(CurrentState){
			case States.Floating:
				FloatState(delta);
				break;
			case States.Shooting:
				ShootState(delta);
				break;
		}
		
		MoveAndSlide();
	}

	public void OnScreenEntered()
	{
		CurrentState = States.Shooting;
	}

	private void FloatState(double delta)
	{
		PlayAnimation(AnimationIdle);

		EnableParticles(FloatParticles, true);
        EnableParticles(ShootParticles, false);
		
		Velocity = new Vector2(-Speed, Velocity.Y);		
	}

	private void ShootState(double delta)
	{
		PlayAnimation(AnimationShoot);

		EnableParticles(FloatParticles, false);
        EnableParticles(ShootParticles, true);

		Velocity = new Vector2(0, Velocity.Y);

		Shoot();
	}

	private void PlayAnimation(string animationName)
    {
        if (CurrentAnimation != animationName)
        {
            Animation.Play(animationName);
            CurrentAnimation = animationName;
        }
    }

	private void EnableParticles(Node2D particle, bool enabled)
	{
        if (particle is CpuParticles2D cpu)
            cpu.Emitting = enabled;
        else if (particle is GpuParticles2D gpu)
            gpu.Emitting = enabled;
	}

	private void Shoot()
	{
		if (!CanShoot) return;

    	var player = GetTree().GetFirstNodeInGroup("player") as Node2D;

    	if (player == null) return;

    	CanShoot = false;
   	 	ShootTimer.Start();

    	var projectile = SkarnianProjectileScene.Instantiate<SkarnianProjectile>();
    	GetTree().CurrentScene.AddChild(projectile);

    	// Passa a posição atual do player no momento do disparo
    	projectile.Initialize(ProjectileSpawn.GlobalPosition, player.GlobalPosition);
	}

	private void _on_shoot_timer_timeout()
	{
		CanShoot = true;
	}

	public void SetPosition(int num)
	{
		if(num == 2 || num == 5 || num == 8)
		{
			visibleOnScreenNotifier2D.GlobalPosition = Positions[0].GlobalPosition;
		}

		else if(num == 1 || num == 4 || num == 7)
		{
			visibleOnScreenNotifier2D.GlobalPosition = Positions[1].GlobalPosition;
		}

		else if(num == 0 || num == 3 || num == 6)
		{
			visibleOnScreenNotifier2D.GlobalPosition = Positions[2].GlobalPosition;
		}
	}
}
