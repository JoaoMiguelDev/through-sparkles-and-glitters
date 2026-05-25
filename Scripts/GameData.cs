using Godot;
using System;

public partial class GameData : Node
{
	[Signal] public delegate void ScoreChangedEventHandler();
	[Signal] public delegate void EnemieKilledEventHandler();
	public static GameData Instance;
	
	//Score Variables
	private int _score = 0;
	public int Score
	{
		get => _score;
		set
		{
			_score = value;
			EmitSignal(SignalName.ScoreChanged);
		}
	}

	private int _enemiesKilled = 0;
	public int EnemiesKilled
	{
		get => _enemiesKilled;
		set
		{
			_enemiesKilled = value;
			EmitSignal(SignalName.EnemieKilled);
		}
	}
	
	public override void _Ready()
	{
		Instance = this;
	}

	public void ResetScore()
	{
		Score = 0;
	}


}
