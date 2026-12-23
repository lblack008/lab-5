using Godot;
using System;

[GlobalClass]
public partial class Enemy : CharacterBody3D
{
	[Export]
	public float PatrolSpeed = 3f;
	[Export]
	public float ChaseSpeed = 5f;
	[Export]
	public float RetreatSpeed = 5f;
	[Export]
	public float AttackRadius = 2f;
	[Export]
	public float StopRadius = 0.5f;
	[Export]
	public float RetreatDist = 10f;
	[Export]
	public float LowHeath = 30f;
	[Export]
	public float Damage = 10f;
	[Export]
	public float RecoverySpeed = 10f;
	[Export]
	public float CoolDown = 1.5f;
	[Export]
	public float Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	public HealthComponent HComponent {get; private set;}
	public VisibilityComponent VComponent {get; private set;}
	public StateMachine SMachine {get; private set; }
	public Node3D Target;

    public override void _Ready()
    {
        HComponent = GetNodeOrNull<HealthComponent>("HealthComponent");
		VComponent = GetNodeOrNull<VisibilityComponent>("VisibilityComponent");
		SMachine = GetNodeOrNull<StateMachine>("StateMachine");
    }

    public override void _PhysicsProcess(double delta)
	{
		Target = VComponent.getTarget();

		if (!IsOnFloor()) Velocity = new Vector3(Velocity.X, Velocity.Y - Gravity * (float)delta, Velocity.Z);
		else Velocity = new Vector3(Velocity.X, 0, Velocity.Z);

		MoveAndSlide();
	}

	public Godot.Collections.Array<Node3D> GetPatrolPoints()
	{
		Node3D all = GetNodeOrNull<Node3D>("PatrolPoints");
		Godot.Collections.Array<Node> children = all.GetChildren();
		Godot.Collections.Array<Node3D> points = new Godot.Collections.Array<Node3D>();

		for (int i = 0; i < children.Count; i++) points.Add(children[i] as Node3D);
		return points;
	}

	public void Move(Vector3 position, float speed)
	{
		Vector3 direction = position - GlobalPosition;
		DirectionForMove(direction, speed);
	}

	public void Stop()
	{
		Velocity = new Vector3(0, Velocity.Y, 0);
	}

	public void DirectionForMove(Vector3 direction, float speed)
	{
		direction.Y = 0;
		if (direction.LengthSquared() > 0.001f)
		{
			direction = direction.Normalized();
			LookAt(GlobalPosition + direction); 
			Velocity = new Vector3(direction.X * speed, Velocity.Y, direction.Z * speed);
		}
		else Stop();
	}
}
