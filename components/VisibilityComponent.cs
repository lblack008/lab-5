using Godot;
using System;

[GlobalClass]
public partial class VisibilityComponent : Node
{
	[Export]
	private float detectionRange = 5f;
	private Node3D _enemy;
	private Node3D _target;

	public override void _Ready()
	{
		_enemy = GetParentOrNull<CharacterBody3D>();
		_target = GetTree().GetFirstNodeInGroup("Player") as Node3D;
	}

	public bool CanDamage()
	{
		// делаем +1, чтобы если цель была нулевая, обязательно вернулся false 
		float dist = detectionRange + 1;
		if (_target != null) dist = _enemy.GlobalPosition.DistanceTo(_target.GlobalPosition);
		return dist <= detectionRange;
	}

	public Node3D getTarget()
	{
		return _target;
	}
}
