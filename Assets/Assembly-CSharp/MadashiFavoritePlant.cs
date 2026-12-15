using UnityEngine;

public class MadashiFavoritePlant : MonoBehaviour
{
	public SpringJoint joint;

	private Vector3 initialConnectAnchor;

	private void OnEnable()
	{
		joint.connectedAnchor = initialConnectAnchor;
		joint.autoConfigureConnectedAnchor = false;
	}

	private void Start()
	{
		initialConnectAnchor = joint.connectedAnchor;
		joint.autoConfigureConnectedAnchor = false;
	}
}
