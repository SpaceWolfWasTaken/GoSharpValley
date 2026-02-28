using Godot;
using System;
using System.Linq;
using System.Runtime.InteropServices;

public partial class Level : Node2D
{
	[Export]
	public Gradient DaytimeColor;
	
	private TileMapLayer _soilLayer, _soilWaterLayer, _grassLayer;

	private PackedScene _plantScene = GD.Load<PackedScene>("res://scenes/objects/plant.tscn");
	private Player _player;
	private Godot.Collections.Array<Vector2I> _usedCells = [];
	private Timer _dayTimer;
	private CanvasModulate _daytimeColorCanvas;
	private ColorRect _dayTransitionMaterial;

	private PackedScene _plantInfoScene =  GD.Load<PackedScene>("res://scenes/ui/plant_info.tscn");


	[Export]
	private bool _debugLayer = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_grassLayer = GetNode<TileMapLayer>("Layers/GrassLayer");
		_soilLayer = GetNode<TileMapLayer>("Layers/SoilLayer");
		_soilWaterLayer = GetNode<TileMapLayer>("Layers/SoilWaterLayer");
		_player = GetNode<Player>("Objects/Player");
		_dayTimer = GetNode<Timer>("Timers/DayTimer");
		_daytimeColorCanvas = GetNode<CanvasModulate>("Overlay/DaytimeColor");
		_dayTransitionMaterial = GetNode<ColorRect>("Overlay/CanvasLayer/DayTransitionLayer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float daytimePoint = 1 - (float)(_dayTimer.TimeLeft / _dayTimer.WaitTime);
		var color = DaytimeColor.Sample(daytimePoint);
		_daytimeColorCanvas.Color = color;
		if (Input.IsActionJustPressed("day_change"))
			DayRestart();
	}

	public override void _PhysicsProcess(double delta)
	{
		if(_debugLayer)
			DebugViewToolPosition();
	}
	
	public void OnPlayerToolUse(int tool, Vector2 pos)
	{
		Vector2I gridCoord = new((int)(pos.X / Data.TileSize), (int)(pos.Y / Data.TileSize));
		gridCoord.X += pos.X < 0 ? -1 : 0;
		gridCoord.Y += pos.Y < 0 ? -1 : 0;
		Enums.ToolEnum currentTool = (Enums.ToolEnum)tool;
		Godot.Collections.Array<Vector2I> gridCoordArray = new(){gridCoord};
		TileData cell;
		bool hasSoil = _soilLayer.GetUsedCells().Contains(gridCoord);
		switch(currentTool)
		{
			case Enums.ToolEnum.HOE:
				cell = _grassLayer.GetCellTileData(gridCoord);
				if(cell is not null)
					if((bool) cell.GetCustomData("Farmable"))
						_soilLayer.SetCellsTerrainConnect(gridCoordArray, 0, 0); //Collection, TerrainSet, Terrain
				break;
			case Enums.ToolEnum.WATER:
				// cell = _soilLayer.GetCellTileData(gridCoord);
				// if(!(cell is null))
				if(hasSoil)
					_soilWaterLayer.SetCell(gridCoord, 0, new Vector2I(GD.RandRange(0,2), 0));
				break;
			case Enums.ToolEnum.FISH:
				if(!_grassLayer.GetUsedCells().Contains(gridCoord))
					GD.Print("Fish");
				break;
			case Enums.ToolEnum.SEED:
				if(hasSoil && !_usedCells.Contains(gridCoord))
				{
					PlantRes plantRes = new();
					plantRes.Setup(_player.CurrentSeed);
					Plant plant = _plantScene.Instantiate<Plant>();
					plant.Setup(gridCoord, GetNode<Node2D>("Objects"), plantRes,Callable.From<Vector2I>(PlantDeath));
					_usedCells.Add(gridCoord);

					PlantInfo plantInfo = (PlantInfo) _plantInfoScene.Instantiate();
					plantInfo.Setup(plantRes);
					GetNode<PlantInfoContainer>("Overlay/CanvasLayer/PlantInfoContainer").Add(plantInfo);
				}
				break;
			case Enums.ToolEnum.AXE or Enums.ToolEnum.SWORD:
				// foreach (Tree obj in GetTree().GetNodesInGroup("Objects").Cast<Tree>())
				// {
				// 	if(obj.Position.DistanceTo(pos)<20)
				// 		obj.Hit(tool);
					
				// }
				foreach (Node2D obj in GetTree().GetNodesInGroup("Objects").Cast<Node2D>())
				{
					if(obj.Position.DistanceTo(pos)<20 && obj is IHittable hittable)
						hittable.Hit(tool);
				}
				break;
			default:
				GD.Print("Invalid enum value for tool", nameof(currentTool));
				break;
		};
	}

    public void OnPlayerDiagnose()
	{
		var plantInfo = GetNode<PlantInfoContainer>("Overlay/CanvasLayer/PlantInfoContainer");
		plantInfo.Visible = !plantInfo.Visible;
	}

	private void DebugViewToolPosition()
	{
		Vector2 pos = _player.Position + _player.lastDirection * 16 + new Vector2(0,4);
		Vector2I gridCoord = new((int) pos.X / Data.TileSize, (int) pos.Y / Data.TileSize);
		gridCoord.X += pos.X < 0 ? -1 : 0;
		gridCoord.Y += pos.Y < 0 ? -1 : 0;
		GetNode<TileMapLayer>("Layers/DebugLayer").Clear();
		GetNode<TileMapLayer>("Layers/DebugLayer").SetCell(gridCoord, 0, new Vector2I(1,3));
	}

	public void DayRestart()
	{
		Tween tween = CreateTween();
		tween.TweenProperty(_dayTransitionMaterial.Material, "shader_parameter/progress", 1.0, 1.0);
		tween.TweenInterval(0.5);
		tween.TweenCallback(Callable.From(LevelReset));
		tween.TweenProperty(_dayTransitionMaterial.Material, "shader_parameter/progress", 0.0, 1.0);
	}

	public void LevelReset()
	{
		foreach (Plant plant in GetTree().GetNodesInGroup("Plants").Cast<Plant>())
		{
			plant.Grow(_soilWaterLayer.GetUsedCells().Contains(plant.Coord));
		}
		_soilWaterLayer.Clear();
		GetNode<PlantInfoContainer>("Overlay/CanvasLayer/PlantInfoContainer").UpdateAll();

		_dayTimer.Start();
		foreach (Node tree in GetTree().GetNodesInGroup("Objects"))
		{
			if(tree is Tree _tree)
				_tree.Reset();
		}
	}

	public void PlantDeath(Vector2I coord)
	{
		_usedCells.Remove(coord);
	}

	
}
