using Godot;
using System;

public abstract partial class Enemy : CharacterBody2D
{
	[Export] public virtual PackedScene FloatingPointsScene { get; set; }
	public abstract int Health { get; set; }
	public abstract int PointsGiven { get; set; }

	public abstract void TakeDamage(int amount);

	public abstract void Die();

	protected void DisplayPoints()
	{
		var FloatingPoints = FloatingPointsScene.Instantiate<FloatingPoints>();
		GetTree().CurrentScene.AddChild(FloatingPoints);
		FloatingPoints.Initialize(PointsGiven, GlobalPosition);
	}
}
