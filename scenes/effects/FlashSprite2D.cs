using Godot;
using System;

public partial class FlashSprite2D : Sprite2D
{

	public void Flash(float startDuration = 0.2f, float endDuration = 0.2f, Callable? callback = null)
	{
		Tween tween = CreateTween();
		tween.TweenProperty(Material, "shader_parameter/Progress", 1.0, startDuration);
		tween.TweenProperty(Material, "shader_parameter/Progress", 0.0, endDuration);
		if(callback is Callable cb)
			tween.TweenCallback(cb);
	}

}
