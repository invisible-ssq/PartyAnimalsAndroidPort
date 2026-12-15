using Character;
using UnityEngine;

namespace Suyi;

public class StickyBall : MonoBehaviour
{
	public float MaxBreakForce = 10000f;

	public float MinBreakForce = 3000f;

	public float BreakForceDrainSpeed = 10f;

	[Range(0f, 1f)]
	public float StickTogetherProbability = 0.25f;

	public string[] IgnoreNameContains;

	public float IgnoreNameBreakForce = 5000f;

	private void Update()
	{
		FixedJoint[] components = GetComponents<FixedJoint>();
		foreach (FixedJoint fixedJoint in components)
		{
			if ((!(fixedJoint.connectedBody != null) || (bool)fixedJoint.connectedBody.GetComponentInParent<MainController>()) && !(fixedJoint.breakForce <= MinBreakForce))
			{
				fixedJoint.breakForce -= BreakForceDrainSpeed * Time.deltaTime;
			}
		}
	}

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.GetComponentInParent<MainController>() != null)
		{
			FixedJoint[] components = GetComponents<FixedJoint>();
			foreach (FixedJoint fixedJoint in components)
			{
				if (fixedJoint.connectedBody != null && fixedJoint.connectedBody.GetComponentInParent<MainController>() != null && fixedJoint.connectedBody.GetComponentInParent<MainController>() == other.gameObject.GetComponentInParent<MainController>())
				{
					return;
				}
			}
		}
		float num = Random.Range(0f, 1f);
		if (num >= StickTogetherProbability)
		{
			FixedJoint[] components2 = GetComponents<FixedJoint>();
			foreach (FixedJoint obj in components2)
			{
				Object.Destroy(obj);
			}
		}
		FixedJoint fixedJoint2 = base.gameObject.AddComponent<FixedJoint>();
		fixedJoint2.connectedBody = other.transform.GetComponent<Rigidbody>();
		string[] ignoreNameContains = IgnoreNameContains;
		foreach (string text in ignoreNameContains)
		{
			if (other.transform.name.ToLower().Contains(text.ToLower()))
			{
				fixedJoint2.breakForce = IgnoreNameBreakForce;
				return;
			}
		}
		fixedJoint2.breakForce = MaxBreakForce;
	}
}
