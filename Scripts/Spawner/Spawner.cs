using Godot;
using System;

public partial class Spawner : Node2D
{
	//Spawns enemies in a 3x3 matrix following this index order:

	// |0	1	2|
	// |3	4	5|
	// |6	7	8|

	[Export] public Godot.Collections.Array<Marker2D> SpawnPoints { get; set; } = new();

	public void SpawnEnemies(Godot.Collections.Array<PackedScene> EnemyScenes)
	{
		for(int i = 0; i < 9 && i < EnemyScenes.Count; i++)
		{
			if(EnemyScenes[i] == null) continue;
			var enemy = EnemyScenes[i].Instantiate<Enemy>();

			if(enemy is Skarnian skarnian)
			{
				skarnian.SetPosition(i);
			}
			
			enemy.GlobalPosition = SpawnPoints[i].GlobalPosition;
			GetParent().AddChild(enemy);
		}
	}


}
