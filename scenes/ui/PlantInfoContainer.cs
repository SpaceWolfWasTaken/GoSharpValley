using Godot;
using System;
using System.Linq;

public partial class PlantInfoContainer : Control
{
	public void Add(PanelContainer child)
	=> GetNode<VBoxContainer>("MarginContainer/ScrollContainer/VBoxContainer").AddChild(child);

	public void UpdateAll()
	{
		foreach (PlantInfo plantInfo in GetNode<VBoxContainer>("MarginContainer/ScrollContainer/VBoxContainer").GetChildren().Cast<PlantInfo>())
		{
			plantInfo.Update();
		}
	}
}
