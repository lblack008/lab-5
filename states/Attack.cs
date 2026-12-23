using Godot;
using System;

public partial class Attack : State
{
    private float attackTimer;
    public override void Enter()
    {
        GD.Print("Enter Attack State");

        _enemy.Stop();
        attackTimer = 0;
    }

    public override void Exit()
    {
        GD.Print("Exit Attack State");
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

        Vector3 direction = _enemy.GlobalPosition - target.GlobalPosition;
        direction.Y = 0;

        direction.Y = 0;
		if (direction.LengthSquared() > 0.001f)
		{
			direction = direction.Normalized();
			_enemy.LookAt(_enemy.GlobalPosition + direction, Vector3.Up); 
		}

        float dist = _enemy.GlobalPosition.DistanceTo(target.GlobalPosition);
        if (dist > _enemy.AttackRadius)
        {
            _stateMachine.ChangeState("Chase");
            return;
        }

        attackTimer -= (float)delta;
        if (attackTimer <= 0)
        {
            AttackTarget(target);
            attackTimer = _enemy.CoolDown;
        }
    }

    private void AttackTarget(Node3D target)
    {
        HealthComponent health = target.FindChild("HealthComponent", true, false) as HealthComponent;

        if (health != null)
        {
            health.TakeDamage(_enemy.Damage);
            GD.Print("Attack Player");
        }
    }
}
