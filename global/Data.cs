using Godot;
using System.Collections.Generic;

public partial class Data : Node
{
	public const int TileSize = 16;
	
	public static Dictionary<Enums.StyleEnum, Texture2D> PlayerSkins = new()
	{
		{Enums.StyleEnum.BASIC, PlayerSkinHelper("main_basic.png")},
		{Enums.StyleEnum.BASEBALL, PlayerSkinHelper("main_blue.png")},
		{Enums.StyleEnum.COWBOY, PlayerSkinHelper("main_cowboy.png")},
		{Enums.StyleEnum.ENGLISH, PlayerSkinHelper("main_grey.png")},
		{Enums.StyleEnum.STRAW, PlayerSkinHelper("main_straw.png")},
		{Enums.StyleEnum.BEANIE, PlayerSkinHelper("main_red.png")}
	};
	
	public static Dictionary<Enums.SeedEnum, Seed> PlantData = new()
	{
		{Enums.SeedEnum.TOMATO, new Seed(
			"Tomato", "tomato.png", 3, 0.6f, 3, Enums.ItemEnum.TOMATO
		)},
		{Enums.SeedEnum.CORN, new Seed(
			"Corn", "corn.png", 3, 1.0f, 2, Enums.ItemEnum.CORN
		)},
		{Enums.SeedEnum.PUMPKIN, new Seed(
			"Pumpkin", "pumpkin.png", 3, 0.3f, 3, Enums.ItemEnum.PUMPKIN
		)},
		{Enums.SeedEnum.WHEAT, new Seed(
			"Wheat", "wheat.png", 3, 1.0f, 3, Enums.ItemEnum.WHEAT
		)}
	};
	
	public static Dictionary<Enums.MachineEnum, Machine> MachineUpgradeCost = new()
	{
		{
			Enums.MachineEnum.SPRINKLER, 
			new Machine(
				"Sprinkler", CostHelper(Enums.ItemEnum.TOMATO, 30, Enums.ItemEnum.WHEAT, 20), "sprinkler.png"
			)
		},
		{
			Enums.MachineEnum.FISHER, 
			new Machine(
				"Fishing Rod", CostHelper(Enums.ItemEnum.WOOD, 25, Enums.ItemEnum.FISH, 15), "fisher.png"
			)
		},
		{
			Enums.MachineEnum.SCARECROW,
			new Machine(
				"Scarecrow", CostHelper(Enums.ItemEnum.PUMPKIN, 15, Enums.ItemEnum.CORN, 15), "scarecrow.png"
			)
		}
	};
	
	public static List<Dictionary<Enums.ItemEnum, int>> HouseCost =
	[
		HouseCostHelper(0,0),
		HouseCostHelper(30,20),
		HouseCostHelper(40,30)
	];
	
	public static Dictionary<Enums.StyleEnum, Style> StyleUpgrades = new()
	{
		{Enums.StyleEnum.COWBOY, new Style("Cowboy", "cowboy.png")},
		{Enums.StyleEnum.ENGLISH, new Style("Oldie", "english.png")},
		{Enums.StyleEnum.BASEBALL, new Style("Baseball", "blue.png")},
		{Enums.StyleEnum.BEANIE, new Style("Beanie", "beanie.png")},
		{Enums.StyleEnum.STRAW, new Style("Straw", "straw.png")}
	};
	
	public static Dictionary<Enums.ToolEnum, string> ToolStateAnimations = new()
	{
		{Enums.ToolEnum.HOE, "Hoe"},
		{Enums.ToolEnum.AXE, "Axe"},
		{Enums.ToolEnum.WATER, "Water"},
		{Enums.ToolEnum.SWORD, "Sword"},
		{Enums.ToolEnum.FISH, "Fish"},
		{Enums.ToolEnum.SEED, "Seed"}
	};
	
	
	
	//Helpers
	
	public static Dictionary<Enums.ItemEnum, int> CostHelper(
		Enums.ItemEnum itemOne, int costOne, Enums.ItemEnum itemTwo, int costTwo
		)
	{
		return new Dictionary<Enums.ItemEnum, int>
		{
			{itemOne, costOne},
			{itemTwo, costTwo}
		};
	}
	
	public static Dictionary<Enums.ItemEnum, int> HouseCostHelper(
		int woodCost, int appleCost
	) => CostHelper(Enums.ItemEnum.WOOD, woodCost, Enums.ItemEnum.APPLE, appleCost);
	
	public static Texture2D PlayerSkinHelper(string texture) 
	=> GD.Load<Texture2D>("res://graphics/characters/main/"+texture);

	public static Texture2D IconHelper(string texture)
	=> GD.Load<Texture2D>("res://graphics/icons/"+texture);
}
