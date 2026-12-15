using AssetBundles;
using UnityEngine;

public class DoorConfigReader : MonoBehaviour
{
	private ShockWaveMechanicsConfig config;

	private Rigidbody rb;

	public bool isFrontDoor;

	private void Start()
	{
		config = AssetBundleManager.LoadAssetFromFile<ShockWaveMechanicsConfig>("mechanicsconfig", "ShockWaveMechanicsConfig");
		rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (isFrontDoor)
		{
			rb.drag = config.frontDoorDrag;
		}
		else
		{
			rb.drag = config.backDoorDrag;
		}
	}
}
