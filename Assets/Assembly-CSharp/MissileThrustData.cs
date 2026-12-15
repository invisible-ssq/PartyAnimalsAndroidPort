using UnityEngine;

[CreateAssetMenu(fileName = "Missile Thrust Data", menuName = "Create Missile Thrust Data", order = 51)]
public class MissileThrustData : ScriptableObject
{
	public MissileThrustParameters data = new MissileThrustParameters();
}
