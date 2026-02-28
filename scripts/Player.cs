using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private Vector2 _direction;
	public Vector2 lastDirection;
	private float _speed = 50.0f;
	private bool _canMove = true;
	private Enums.ToolEnum _currentTool = Enums.ToolEnum.AXE;
	private Enums.SeedEnum _currentSeed = Enums.SeedEnum.TOMATO;

	public Enums.ToolEnum CurrentTool{get => _currentTool;}

	public Enums.SeedEnum CurrentSeed{get => _currentSeed;}
	

	private AnimationTree _animationTree;
	private AnimationNodeStateMachinePlayback _moveStateMachine, _toolStateMachine;
	
	[Signal]
	public delegate void ToolUseEventHandler(Enums.ToolEnum tool, Vector2 pos);
	[Signal]
	public delegate void DiagnoseEventHandler();
	
	public override void _Ready()
	{
		_animationTree = GetNode<AnimationTree>("Animation/AnimationTree");
		_moveStateMachine = (AnimationNodeStateMachinePlayback) _animationTree.Get("parameters/MoveStateMachine/playback");
		_toolStateMachine = (AnimationNodeStateMachinePlayback) _animationTree.Get("parameters/ToolStateMachine/playback");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if(_canMove)
		{
			GetBasicInput();
			Move();
			Animate();
		}
		if(_direction !=Vector2.Zero)
			lastDirection = _direction;
	}
	
	public void GetBasicInput()
	{
		if(Input.IsActionJustPressed("seed_forward") && _currentTool == Enums.ToolEnum.SEED)
		{
			_currentSeed = (Enums.SeedEnum) Mathf.PosMod((int) _currentSeed + 1, Enums.GetLength<Enums.SeedEnum>());
			GetNode<ToolUI>("ToolUI").Reveal(false);
		}
		if(Input.IsActionJustPressed("tool_forward") || Input.IsActionJustPressed("tool_backward"))
		{
			float dir = Input.GetAxis("tool_backward", "tool_forward");
			_currentTool = (Enums.ToolEnum) Mathf.PosMod((int)_currentTool + (int)dir, Enums.GetLength<Enums.ToolEnum>());
			GetNode<ToolUI>("ToolUI").Reveal(true);
		}
		if(Input.IsActionJustPressed("action"))
		{
			_toolStateMachine.Travel(Data.ToolStateAnimations[_currentTool]);
			_animationTree.Set("parameters/ToolOneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
			
		}
		if(Input.IsActionJustPressed("diagnose"))
		{
			EmitSignal(SignalName.Diagnose);
		}
	}
	
	public void Move()
	{
		_direction = Input.GetVector("left", "right", "up", "down");
		Velocity =  _direction * _speed;
		MoveAndSlide();
	}
	
	public void Animate()
	{
		if(_direction!= Vector2.Zero)
		{
			_moveStateMachine.Travel("Walk");
			Vector2 directionAnimation = new((float) Math.Round(_direction.X), (float) Math.Round(_direction.Y));
			_animationTree.Set("parameters/MoveStateMachine/Idle/blend_position", directionAnimation);
			_animationTree.Set("parameters/MoveStateMachine/Walk/blend_position", directionAnimation);
			foreach (string animation in Data.ToolStateAnimations.Values)
			{
				_animationTree.Set("parameters/ToolStateMachine/"+animation+"/blend_position", directionAnimation);
			}
		}
		else
		{
			_moveStateMachine.Travel("Idle");
		}
	}
	
	public void OnAnimationTreeAnimationStarted(StringName animName)
	{
		_canMove = false;
	}
	
	public void OnAnimationTreeAnimationFinished(StringName animName)
	{
		_canMove = true;
	}
	
	public void ToolUseEmit()
	{
		EmitSignal(SignalName.ToolUse, (int)_currentTool, Position + lastDirection * 16 + new Vector2(0,4));
	}
	//Exists purely for animation
	public void tool_use_emit() => ToolUseEmit();
}
