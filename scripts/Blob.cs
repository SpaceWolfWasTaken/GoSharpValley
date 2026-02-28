using Godot;
using System;

public partial class Blob : CharacterBody2D, IHittable
{

	private Vector2 _direction, _pushDirection;
	private int _speed = 20;
	[Export]
	private int _pushDistance = 130;
	private Player _player;

	[Export]
	private int _health = 3;
	public int Health
	{
		get => _health;
		set
		{
			_health = value;
			if(_health<=0)
			{
				Death();
			}
		}
	}

    public override void _Ready()
    {
        _player =(Player) GetTree().GetFirstNodeInGroup("Player"); //as Player;
    }

    public override void _PhysicsProcess(double delta)
    {
        _direction = (_player.Position - Position).Normalized();
		Velocity = _direction * _speed + _pushDirection;
		MoveAndSlide();
    }

	public void Push()
	{
		Tween tween = GetTree().CreateTween();
		Vector2 target = (_player.Position - Position).Normalized() * -1 * _pushDistance;
		tween.TweenProperty(this, "_pushDirection", target, 0.1);
		tween.TweenProperty(this, "_pushDirection", Vector2.Zero, 0.2);
	}

	private void Death()
	{
		_speed = 0;
		GetNode<AnimationPlayer>("AnimationPlayer").CurrentAnimation = "explode";

	}

	public void Hit(int tool)
	{
		if ((Enums.ToolEnum) tool == Enums.ToolEnum.SWORD)
		{
			GetNode<FlashSprite2D>("FlashSprite2D").Flash();
			Push();
			Health -= 1;
		}
	}
}
