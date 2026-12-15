using UnityEngine;

public class PlatformBreak : MonoBehaviour
{
	private ConfigurableJoint[] thisCJ;

	public float countDown = 180f;

	private SoftJointLimit softJointLimit;

	public float configurableJointLimit = 5f;

	private void Start()
	{
		thisCJ = GetComponents<ConfigurableJoint>();
	}

	public void Update()
	{
		if (!SingletonMonoBehaviour<Initialize>.singleton.isStartTime || !(countDown <= 0f))
		{
			return;
		}
		ConfigurableJoint[] array = thisCJ;
		foreach (ConfigurableJoint configurableJoint in array)
		{
			if (configurableJoint != null)
			{
				softJointLimit.limit = configurableJointLimit;
				configurableJoint.linearLimit = softJointLimit;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Edge"))
		{
			ConfigurableJoint[] array = thisCJ;
			foreach (ConfigurableJoint configurableJoint in array)
			{
				if (configurableJoint != null)
				{
					configurableJoint.breakForce = 1f;
				}
			}
		}
		else if (other != null && other.name.StartsWith("Wave") && SingletonMonoBehaviour<Wave>.singleton.randomSeed % 2 == 0)
		{
			if (SingletonMonoBehaviour<Wave>.singleton.m_Timer < 76f)
			{
				countDown -= 1f;
			}
			else
			{
				countDown -= 1.5f;
			}
		}
	}
}
