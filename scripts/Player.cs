using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
	[Export]
	public float Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	[Export]
    public float Speed = 5f;

	 public override void _PhysicsProcess(double delta)
    {
        // Получаем направление движения
        Vector2 input = Input.GetVector("left", "right", "forward", "back");
		// Перемещение по горизонтальной плоскости
        Velocity = new Vector3(input.X * Speed, Velocity.Y, input.Y * Speed);

		if (!IsOnFloor()) Velocity = new Vector3(Velocity.X, Velocity.Y - Gravity * (float)delta, Velocity.Z);
		else  Velocity = new Vector3(Velocity.X, 0, Velocity.Z);
        
		MoveAndSlide();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("quit")) GetTree().Quit();
		if (@event.IsActionPressed("take_damage"))
		{
			foreach (Node enemy in GetTree().GetNodesInGroup("Enemy"))
			{
				if (enemy is Enemy e)
				{
					e.HComponent.TakeDamage(10f);
					break;
				}
			}
		}
	}
}
