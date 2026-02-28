using Godot;
using System;

public partial class Plant : StaticBody2D
{

	public Vector2I Coord;
	
	[Export]
	public PlantRes Res;

	[Signal]
	public delegate void DeathEventHandler(Vector2I coord);

	private FlashSprite2D _sprite;

	public void Setup(Vector2I gridCoord, Node2D parent, PlantRes newRes, Callable plantDeathFunction)
	{
		Position = gridCoord * Data.TileSize + new Vector2I(8,5);
		parent.AddChild(this);
		Coord = gridCoord;
		Res=newRes;
		_sprite = GetNode<FlashSprite2D>("FlashSprite2D");
		_sprite.Texture = Res.Texture;
		Connect(SignalName.Death, plantDeathFunction);
		
	}

	public void Grow(bool watered)
	{
		if(watered)
			Res.Grow(_sprite);
		else
			Res.Decay(this);
		if(Res.Dead)
			EmitSignal(SignalName.Death, Coord);
		
	}

	public void OnCollisionAreaBodyEntered(Node2D _body)
	{
		if (Res.GetComplete())
		{
			_sprite.Flash(endDuration:0.4f, callback: Callable.From(QueueFree));
			EmitSignal(SignalName.Death, Coord);
			Res.Dead = true;
		}
	}
}
