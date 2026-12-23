using Godot;
using System;

public partial class Chase : State
{
    public override void Enter()
    {
        GD.Print("Enter Chase State");
    }

    public override void Exit()
    {
        GD.Print("Exit Chase State");
		_enemy.Stop();
    }

    public override void Process(double delta)
    {
        if (_enemy.HComponent.IslowHealth(_enemy.LowHeath))
		{
			_stateMachine.ChangeState("Retreat");
			return;
		}

		Node3D target = _enemy.Target;
		
		if (target == null)
		{
			_stateMachine.ChangeState("Patrol");
			return;
		}

		float dist = _enemy.GlobalPosition.DistanceTo(target.GlobalPosition);
		if (dist <= _enemy.AttackRadius)
		{
			_stateMachine.ChangeState("Attack");
			return;
		}

		if (!_enemy.VComponent.CanDamage())
		{
			_stateMachine.ChangeState("Patrol");
			return;
		}

		_enemy.Move(target.GlobalPosition, _enemy.ChaseSpeed);
    }

}
