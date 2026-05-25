using Godot;
using System;

public partial class HudStat : AnimatedSprite2D
{
	public override void _Ready()
	{
		Refill();
	}

	public void Refill()
	{
		Play("full");
	}

	public void Empty()
	{
		Play("empty");
	}
}
