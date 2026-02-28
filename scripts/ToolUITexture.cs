using Godot;
using System;

public partial class ToolUITexture : Control
{

	private Enum _toolEnum;
	public Enum ToolEnum{get => _toolEnum;}
	public void Setup(Enum newToolEnum, Texture2D mainTexture)
	{
		_toolEnum = newToolEnum;
		GetNode<TextureRect>("TextureRect").Texture = mainTexture;
	}

	public void  Highlight(bool selected)
	{
		Tween tween = CreateTween();
		Vector2 targetSize = selected ? new(20,20) : new(16,16);
		tween.TweenProperty(GetNode<TextureRect>("TextureRect"), "custom_minimum_size", targetSize, 0.1);
	}
}
