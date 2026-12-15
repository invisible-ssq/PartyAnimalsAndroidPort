using UnityEngine;

public class AddTorqueToHammer : MonoBehaviour
{
	public Rigidbody hammer;

	public TutorialGlass glass;

	private void OnTriggerExit(Collider other)
	{
		if (other.transform.parent.name.Contains("Hammer"))
		{
			hammer = null;
		}
	}

	private void Update()
	{
		if (hammer != null && glass == null)
		{
			hammer.angularVelocity = -Vector3.forward * 2f;
		}
	}
}
