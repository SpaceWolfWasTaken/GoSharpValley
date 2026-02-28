using Godot;
using System;

public partial class PlantInfo : PanelContainer
{
	private PlantRes _res;
	public void Setup(PlantRes newRes)
	{
		_res = newRes;
		GetNode<Label>("HBoxContainer/VBoxContainer/NameLabel").Text = _res.Name;
		GetNode<TextureRect>("HBoxContainer/IconTexture").Texture = _res.IconTexture;

		//Progress Bar
		GetNode<TextureProgressBar>("HBoxContainer/VBoxContainer/GrowthBar").MaxValue = _res.HFrames;
		GetNode<TextureProgressBar>("HBoxContainer/VBoxContainer/DeathBar").MaxValue = _res.DeathMax;

		Update();
		_res.Connect("changed", Callable.From(QueueFree));

	}

	public void Update()
	{
		GetNode<TextureProgressBar>("HBoxContainer/VBoxContainer/GrowthBar").Value = _res.Age;
		GetNode<TextureProgressBar>("HBoxContainer/VBoxContainer/DeathBar").Value = _res.DeathCount;
	}

}
