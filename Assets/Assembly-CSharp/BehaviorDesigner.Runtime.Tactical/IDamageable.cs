namespace BehaviorDesigner.Runtime.Tactical;

public interface IDamageable
{
	void Damage(float amount);

	bool IsAlive();
}
