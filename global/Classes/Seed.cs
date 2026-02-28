public class Seed
{
	public string GraphicTexture {get; set;}
	public string IconTexture {get; set;}
	public string Name {get; set;}
	public int HFrames {get; set;} = 3;
	public float GrowSpeed {get; set;}
	public int DeathMax {get; set;}
	public Enums.ItemEnum Reward {get; set;}
	
	public Seed(string name, string texture, int hFrames, float growSpeed, int deathMax, Enums.ItemEnum reward)
	{
			GraphicTexture = "res://graphics/plants/"+texture;
			IconTexture = "res://graphics/icons/"+texture;
			Name = name;
			HFrames = hFrames;
			GrowSpeed = growSpeed;
			DeathMax = deathMax;
			Reward = reward;
	}
}
