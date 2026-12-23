using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Node
{
	[Export]
	private float maxHealth = 100f;
	public float CurrentHealth {get; private set;}

    public override void _Ready()
    {
        CurrentHealth = maxHealth;
    }

	public void TakeDamage(float damage)
	{
		CurrentHealth -= damage;
		CurrentHealth = Math.Max(0f, CurrentHealth);
		GD.Print(GetParent().Name + "health: " + CurrentHealth);
	}

	public void Heal(float h)
	{
		CurrentHealth += h;
		CurrentHealth = Math.Min(maxHealth, CurrentHealth);
		GD.Print(GetParent().Name + "health: " + CurrentHealth);
	}

	public bool IslowHealth(float h)
	{
		return CurrentHealth <= h;
	}

	public bool IsFullHealth()
	{
		return CurrentHealth >= maxHealth;	
	}
}
