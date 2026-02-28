using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class ToolUI : Control
{

	private Dictionary<Enums.ToolEnum, Texture2D> _toolTextures = new(){
		{Enums.ToolEnum.HOE, Data.IconHelper("hoe.png")},
		{Enums.ToolEnum.AXE, Data.IconHelper("axe.png")},
		{Enums.ToolEnum.WATER, Data.IconHelper("water.png")},
		{Enums.ToolEnum.SWORD, Data.IconHelper("sword.png")},
		{Enums.ToolEnum.FISH, Data.IconHelper("fish.png")},
		{Enums.ToolEnum.SEED, Data.IconHelper("wheat.png")}
	};
	
	private Dictionary<Enums.SeedEnum, Texture2D> _seedTextures = new(){
		{Enums.SeedEnum.CORN, Data.IconHelper("corn.png")},
		{Enums.SeedEnum.PUMPKIN, Data.IconHelper("pumpkin.png")},
		{Enums.SeedEnum.TOMATO, Data.IconHelper("tomato.png")},
		{Enums.SeedEnum.WHEAT, Data.IconHelper("wheat.png")}
	};
	
	private PackedScene _toolTextureScene = GD.Load<PackedScene>("res://scenes/ui/tool_ui_texture.tscn");
	private HBoxContainer _toolContainer;
	private HBoxContainer _seedContainer;

	public override void _Ready()
	{
		_toolContainer = GetNode<HBoxContainer>("ToolContainer");
		_seedContainer = GetNode<HBoxContainer>("SeedContainer");
		HideContainers();
		TextureSetup(Enum.GetValues<Enums.ToolEnum>(), _toolTextures, _toolContainer);
		TextureSetup(Enum.GetValues<Enums.SeedEnum>(), _seedTextures, _seedContainer);
	}

	private void TextureSetup<TEnum>(
		TEnum[] enumList, 
		Dictionary<TEnum, Texture2D> textures, 
		HBoxContainer container
		) where TEnum: Enum
	{
		foreach (TEnum tool in enumList)
		{
			ToolUITexture toolTexture = (ToolUITexture)_toolTextureScene.Instantiate();
			toolTexture.Setup(tool, textures[tool]);
			container.AddChild(toolTexture);
		}
	}

	public void Reveal(bool tool)
	{
		GetNode<Timer>("HideTimer").Start();
		HBoxContainer currentContainer = tool ? _toolContainer : _seedContainer;
		Enum target = tool? ((Player) GetParent()).CurrentTool : ((Player) GetParent()).CurrentSeed;
		foreach (ToolUITexture texture in currentContainer.GetChildren().Cast<ToolUITexture>())
		{
			texture.Highlight(target.Equals(texture.ToolEnum));
		}
		HideContainers();
		currentContainer.Show();

	}

	public void OnHideTimerTimeout()
	{
		HideContainers();
	}

	private void HideContainers()
	{
		_toolContainer.Hide();
		_seedContainer.Hide();
	}

}
