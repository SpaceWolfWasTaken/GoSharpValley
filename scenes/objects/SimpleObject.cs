using Godot;
[Tool]
public partial class SimpleObject : StaticBody2D
{
	[Export(PropertyHint.Range, "0,3,1")]
	public int Size { get; set; }
	

	[Export]
	public StyleEnum Style;
	[Export]
	public bool Random;
	[ExportToolButton("Randomize Button")]
	public Callable RandomizeButton => Callable.From(Randomize);
	private readonly StyleEnum[] _enums = [StyleEnum.Bush, StyleEnum.Rock];
	private Sprite2D _sprite;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");

		if(Random)
		{
			Size = GD.RandRange(0, _sprite.Hframes - 1);
			int rng = GD.RandRange(0,1);
			Style = _enums[rng];
		}
		_sprite.FrameCoords = new Vector2I(Size, (int) Style);
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = Size < 2;
		ZIndex = Size < 2 ? -1 : 0;
	}

	public void Randomize()
	{
		Size = GD.RandRange(0, _sprite.Hframes - 1);
		int rng = GD.RandRange(0,1);
		Style = _enums[rng];
		_sprite.FrameCoords = new Vector2I(Size, (int) Style);
	}

    public enum StyleEnum{
		Bush,
		Rock
	}

}
