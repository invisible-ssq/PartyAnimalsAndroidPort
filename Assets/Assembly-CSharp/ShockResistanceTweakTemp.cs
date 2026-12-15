using UnityEngine;

public class ShockResistanceTweakTemp : MonoBehaviour
{
	private CharacterStates cs;

	public float minDur = 0.05f;

	public float maxDur = 3f;

	public float dropSpeed = 0.25f;

	public float riseSpeed = 0.1f;

	private void Start()
	{
		cs = GetComponent<CharacterStates>();
	}

	private void Update()
	{
		cs.SetAntiElectrifiedMinDuration(minDur);
		cs.SetAntiElectrifiedMaxDuration(maxDur);
		cs.SetAntiElectrifiedDropSpeed(dropSpeed);
		cs.SetAntiElectrifiedRiseSpeed(riseSpeed);
	}
}
