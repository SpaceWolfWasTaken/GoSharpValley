using Godot;

[GlobalClass] //Makes it appear in editor.
public partial class PlantRes : Resource
{
	[Export]
	public Texture2D Texture;
	[Export]
	public float GrowSpeed = 1;
	[Export]
	public int HFrames = 3;
	[Export]
	public int DeathMax = 3;
	[Export]
	public string Name;
	[Export]
	public Texture2D IconTexture;
	
	private float _age;
	public float Age{get=>_age;}
	private int _deathCount;
	public int DeathCount{get=>_deathCount;}

	private bool _dead;
	public bool Dead{
		get => _dead;
		set{
			_dead = value;
			EmitChanged();
		}
	}

	public void Grow(Sprite2D sprite)
	{
		_age = Mathf.Min(_age + GrowSpeed, sprite.Hframes - 1);
		sprite.Frame = (int) _age;
		_deathCount = 0;
	}

	public void Decay(StaticBody2D plant)
	{
		_deathCount++;
		if (_deathCount >= DeathMax)
			{
				plant.QueueFree();
				Dead=true;
			}
	}

	public void Setup(Enums.SeedEnum seedEnum)
	{
		Seed seed = Data.PlantData[seedEnum];
		Texture = GD.Load<Texture2D>(seed.GraphicTexture);
		GrowSpeed = seed.GrowSpeed;
		HFrames = seed.HFrames;
		DeathMax = seed.DeathMax;
		IconTexture = GD.Load<Texture2D>(seed.IconTexture);
		Name = seed.Name;
	}

	public bool GetComplete()
	{
		return _age >= HFrames;
	}
}
