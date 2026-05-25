using Godot;
using System;

public partial class Hud : Control
{
	
	[Export] public Godot.Collections.Array<HudStat> Hearts { get; set; } = new();
	[Export] public Godot.Collections.Array<HudStat> Stars { get; set; } = new();
	[Export] private AnimationPlayer Animation;
	[Export] private Label WaveLabel;
	[Export] private Label ScoreLabel;
	[Export] private RichTextLabel WinLabel;
	[Export] private AnimationPlayer WinAnimation;
	public override void _Ready()
	{
		UpdateScore();
	}

	public void UpdateHearts(int current)
	{
    	for(int i = 0; i < Hearts.Count; i++)
    	{
       		if(i < current) Hearts[i].Refill();
        	else Hearts[i].Empty();	
    	}
	}

	public void UpdateStars(int current)
	{
		for(int i = 0; i < Stars.Count; i++)
		{
			if(i < current) Stars[i].Refill();
			else Stars[i].Empty();
		}
	}

	public void UpdateScore()
	{
		ScoreLabel.Text = "Score: " + GameData.Instance.Score;
	}

	public void AnounceWave(int wave)
	{
		if(wave == 6) return; //even though it works, it's not a good solution, it will stay like that until I find out why round 6 is still being displayed
		WaveLabel.Visible = true;
		WaveLabel.Text = "Wave " + wave;
		Animation.Play("blink");
	}

	public void AppearWin()
	{
		WinAnimation.Play("Appear");
	}

}
