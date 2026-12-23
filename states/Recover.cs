using Godot;
using System;

public partial class Recover : State
{
	public override void Enter()
    {
        GD.Print("Enter Recover State");
		_enemy.Stop();
    }

    public override void Exit()
    {
        GD.Print("Exit Recover State");
    }

    public override void Process(double delta)
    {
        _enemy.HComponent.Heal(_enemy.RecoverySpeed * (float)delta);

		if (_enemy.HComponent.IsFullHealth())
		{
			if (_enemy.VComponent.CanDamage())
			{
				_stateMachine.ChangeState("Chase");
			} else
			{
				_stateMachine.ChangeState("Patrol");
			}
		}
    }

}
