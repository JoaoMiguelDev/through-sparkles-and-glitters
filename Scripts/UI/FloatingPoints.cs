using Godot;
using System;

public partial class FloatingPoints : Node2D
{
	[Export] private Label FloatingText;
	[Export] private AnimationPlayer animation;

	public void Initialize(int points , Vector2 SpawnPosition)
	{
		GlobalPosition = SpawnPosition;
		FloatingText.Text = "+" + points;
		animation.Play("float");
	}

	public void OnAnimationFinished(StringName animationName)
	{
		QueueFree();
	}

}
