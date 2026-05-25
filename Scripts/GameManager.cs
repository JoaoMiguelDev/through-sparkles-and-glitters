using Godot;
using System;
using System.Threading.Tasks;

public partial class GameManager : Node
{
	[Export] private Salesia salesia;
	[Export] private Hud hud;
	[Export] private SpawnerManager spawnerManager;
	[Export] private Timer CheckEnemiesTimer;
	private bool IsGameFinished = false;
	public override void _Ready()
	{
		salesia.HealthChanged += OnPlayerHealthChanged;
		salesia.StarChanged += OnPlayerStarChanged;
		salesia.Died += OnSalesiaDied;
		GameData.Instance.ScoreChanged += OnScoreChanged;
		spawnerManager.WavesFinished += OnWavesFinished;

		StartWave();
	}

	private void OnPlayerHealthChanged(int current, int max)
	{
		hud.UpdateHearts(current);
	}

	private void OnPlayerStarChanged(int current, int max)
	{
		hud.UpdateStars(current);
	}

	private void OnSalesiaDied()
	{
		GetTree().CallDeferred("reload_current_scene");
	}

	private void OnScoreChanged()
	{
		hud.UpdateScore();
	}

	private void OnWavesFinished()
	{
		spawnerManager.waveState = SpawnerManager.WaveState.Won;
		IsGameFinished = true;
		hud.AppearWin();
		CheckEnemiesTimer.Stop();
	}

	private bool AreEnemiesAlive()
	{
		var enemiesAlive = GetTree().GetNodesInGroup("enemies");
    	return enemiesAlive.Count > 0;
	}

	private async void StartWave()
	{
    	if (spawnerManager.waveState == SpawnerManager.WaveState.Won) return;
 
    	spawnerManager.waveState = SpawnerManager.WaveState.Ongoing;		
    	hud.AnounceWave(spawnerManager.CurrentWave + 1);
    	await Task.Delay(3500);
    	spawnerManager.SpawnCurrentWave();	
		CheckEnemiesTimer.Start();
	}

	public void OnCheckEnemiesTimerTimeout()
	{
		if (spawnerManager.waveState == SpawnerManager.WaveState.Won) return;


		if (AreEnemiesAlive())
		{
			CheckEnemiesTimer.Start();
		}
		else
		{
			spawnerManager.waveState = SpawnerManager.WaveState.Waiting;
			StartWave();
		}
	}
}
