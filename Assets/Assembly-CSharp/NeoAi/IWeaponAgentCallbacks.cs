namespace NeoAi;

public interface IWeaponAgentCallbacks
{
	void OnWeaponAgentEnter(WeaponAgent weapon);

	void OnWeaponAgentExit(WeaponAgent weapon);
}
