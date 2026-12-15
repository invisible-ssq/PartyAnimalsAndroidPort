using UnityEngine;

public class IchibanRock : MonoBehaviour
{
	private Joint joint;

	private void Start()
	{
		joint = base.transform.GetComponent<FixedJoint>();
	}

	private void Update()
	{
		if (joint == null)
		{
			base.gameObject.layer = LayerMask.NameToLayer("Props");
			Object.Destroy(this);
		}
	}
}
