using Godot;
using System;

public partial class SpawnerManager : Node
{
	[Signal] public delegate void WavesFinishedEventHandler();
	[Export] public Spawner spawner;
	[Export] private PackedScene SkarnianScene;
    [Export] private PackedScene AsteroidScene;
	public int CurrentWave { get; private set; }= 0;
	private Godot.Collections.Array<Godot.Collections.Array<PackedScene>> Waves = new();

	public enum WaveState
	{
		Ongoing,
		Waiting,
		Won
	};

	public WaveState waveState = WaveState.Waiting;

    public override void _Ready()
    {
        InitializeWaves();
    }

    private void InitializeWaves()
    {
		//Wave 1
        Waves.Add(new Godot.Collections.Array<PackedScene>
        {
            null, null, AsteroidScene,
            null, AsteroidScene, null,
            AsteroidScene, null, null
        });

		//Wave 2
        Waves.Add(new Godot.Collections.Array<PackedScene>
        {
            null, null, SkarnianScene,
            AsteroidScene, null, SkarnianScene,
            null, null, SkarnianScene
        });

		//Wave 3
		Waves.Add(new Godot.Collections.Array<PackedScene>
		{
			AsteroidScene, AsteroidScene, AsteroidScene,
			null, null, SkarnianScene,
			AsteroidScene, AsteroidScene, AsteroidScene
		});

		//Wave 4
		Waves.Add(new Godot.Collections.Array<PackedScene>
		{
			AsteroidScene, AsteroidScene, AsteroidScene,
			null, SkarnianScene, SkarnianScene,
			null, SkarnianScene, SkarnianScene
		});

		//Wave 5
		Waves.Add(new Godot.Collections.Array<PackedScene>
		{
			AsteroidScene, SkarnianScene, SkarnianScene,
			AsteroidScene, SkarnianScene, SkarnianScene,
			AsteroidScene, SkarnianScene, SkarnianScene
		});


    }

    public void SpawnCurrentWave()
    {
        if (CurrentWave < Waves.Count)
        {
            spawner.SpawnEnemies(Waves[CurrentWave]);
			CurrentWave ++;
        }
		else
		{
			EmitSignal(SignalName.WavesFinished);
		}
    }

    public void NextWave()
    {
        CurrentWave++;
        SpawnCurrentWave();
    }

	// public bool HasMoreWaves()
	// {
    // 	return CurrentWave < Waves.Count;
	// }

}
