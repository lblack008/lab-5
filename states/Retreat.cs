using Godot;
using System;

public partial class Retreat : State
{
	private float attackTimer;
    public override void Enter()
    {
        GD.Print("Enter Retreat State");
    }

    public override void Exit()
    {
		_enemy.Stop();
        GD.Print("Exit Retreat State");
    }

    public override void Process(double delta)
	{
		Node3D target = _enemy.Target;

		if (target == null)
		{
			_stateMachine.ChangeState("Recover");
			return;
		}

		float dist = _enemy.GlobalPosition.DistanceTo(target.GlobalPosition);
		if (dist >= _enemy.RetreatDist)
		{
			_stateMachine.ChangeState("Recover");
			return;
		}
		
		Vector3 Direction = _enemy.GlobalPosition - target.GlobalPosition;
		Direction.Y = 0;

		_enemy.Move(Direction, _enemy.RetreatSpeed);
	}
}
