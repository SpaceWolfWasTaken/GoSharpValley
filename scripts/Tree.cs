using Godot;
using System;
using System.Linq;
using System.Windows.Markup;

public partial class Tree : StaticBody2D, IHittable
{

	private Texture2D _appleTexture = GD.Load<Texture2D>("res://graphics/plants/apple.png");
	private int _health = 3;
	public int Health{
		set
		{
			_health = value;
			if(_health<0)
			{
				GetNode<FlashSprite2D>("FlashSprite2D").Hide();
				GetNode<Sprite2D>("Stump").Show();
				CollisionShape2D collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
				collisionShape.Shape = new RectangleShape2D()
                {
                    Size = new Vector2(12, 6)
                };
				collisionShape.Position = new Vector2(collisionShape.Position.X, 8);
				//Use to remove all apples if the tree is cut down while apples are present.
				foreach (Node apple in GetNode("Apples").GetChildren())
				{
					apple.QueueFree();
				}
            }
		}
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CreateApples(GD.RandRange(0,3));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Hit(int tool)
	{
		if((Enums.ToolEnum) tool == Enums.ToolEnum.AXE)
		GetNode<FlashSprite2D>("FlashSprite2D").Flash();
		GetApple();
		Health = _health - 1;
	}

	public void CreateApples(int num)
	{
		Godot.Collections.Array<Marker2D> appleMarkers = [.. GetNode<Node2D>("AppleSpawnPositions").GetChildren().OfType<Marker2D>()];
		for (int i = 0; i < num; i++)
		{
			int index = GD.RandRange(0, appleMarkers.Count-1);
			Marker2D posMarker = appleMarkers[index];
			appleMarkers.RemoveAt(index);

			// Marker2D posMarker = appleMarkers[GD.RandRange(0, appleMarkers.Count-1)];
			// appleMarkers.Remove(posMarker);

            Sprite2D sprite = new()
            {
                Texture = _appleTexture
            };
            GetNode<Node2D>("Apples").AddChild(sprite);
			
			sprite.Position = posMarker.Position;
		}
	}

	public void GetApple()
	{
		Godot.Collections.Array<Node> apples = GetNode<Node2D>("Apples").GetChildren();
		if (apples.Count>0)
		{
			apples.PickRandom().QueueFree();
		}
	}

	public void Reset()
	{
		if(_health>0)
		{
			foreach (Node apple in GetNode("Apples").GetChildren())
			{
				apple.QueueFree();
			}
			CreateApples(GD.RandRange(0,3));
			_health = 3;
		}
		
	}
 
}
