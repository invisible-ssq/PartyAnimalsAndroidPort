namespace NeoAi;

public interface IDeadMatchDispositionContext
{
	float GetAttackPrefer();

	float GetFleePrefer();

	float GetDeadZoneFleePrefer();

	float GetThrowPrefer();

	float GetGrabWeaponPrefer();
}
