using System.Collections.Generic;
using Character;
using UnityEngine;

public class PuffBallInflate : NetworkBehaviour, GreenBehaviour.IGreenBehaviour
{
	[SyncField]
	public float ShrinkForce;

	public GameObject ShrinkVisual;

	public ConstantForce CenterMass;

	public float ScaleChangeIndex;

	public ConstantForce CF;

	public float LeakingForce;

	public float LeakingTorque;

	public float LeakForceTweaking;

	private HashSet<MainController> m_Grabbing = new HashSet<MainController>();

	public float TargetVelocity;

	[SyncField]
	public bool isLeaking;

	public ParticleSystem Spit;

	public void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		ShrinkForce = 36f;
		isLeaking = false;
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void OnTriggerStay(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null && other.name.StartsWith("PuffSimu"))
		{
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(base.transform.position - other.transform.position) * ShrinkForce * 100f, ForceMode.Acceleration);
			base.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other.name.StartsWith("GreenFist"))
		{
			m_Grabbing.Add(other.transform.parent.GetComponent<MainController>());
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other.name.StartsWith("GreenFist"))
		{
			m_Grabbing.Remove(other.transform.parent.GetComponent<MainController>());
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (LeakForceTweaking > 1f)
			{
				LeakForceTweaking -= 0.05f;
			}
			if (m_Grabbing.Count > 0)
			{
				ShrinkForce -= 0.01f;
				if (LeakForceTweaking <= 2f)
				{
					LeakForceTweaking += 1f;
				}
			}
			if (ShrinkForce > -10f && !isLeaking)
			{
				ShrinkForce -= 0.02f;
				CF.relativeForce = new Vector3(0f, 0f, 0f);
				CenterMass.torque = new Vector3(0f, 0f, 0f);
				CenterMass.force = new Vector3(0f, 0f, 0f);
			}
			else if (ShrinkForce <= -10f && !isLeaking)
			{
				isLeaking = true;
			}
			if (ShrinkForce < 36f && isLeaking)
			{
				ShrinkForce += 0.1f;
				int num = Mathf.Max(1, m_Grabbing.Count);
				CF.relativeForce = new Vector3(0f, LeakingForce * LeakForceTweaking * (float)num / 2f, LeakingForce * LeakForceTweaking * (float)num);
				CenterMass.torque = new Vector3(0f, LeakingTorque, 0f);
				Rigidbody component = CenterMass.gameObject.GetComponent<Rigidbody>();
				if (component.velocity.magnitude > TargetVelocity)
				{
					component.velocity *= 0.6f;
				}
				if (component.velocity.magnitude < TargetVelocity - 1f && component.velocity != Vector3.zero)
				{
					CenterMass.force += new Vector3(0f, 50f / component.velocity.magnitude, 0f);
				}
				else
				{
					CenterMass.force *= 0.8f;
				}
			}
			else if (ShrinkForce >= 36f && isLeaking)
			{
				isLeaking = false;
			}
		}
		ShrinkVisual.transform.localScale = new Vector3(1f, 1f, 1f) * (1f - ScaleChangeIndex * ShrinkForce / 30f);
		if (isLeaking)
		{
			Spit.Play();
		}
		else
		{
			Spit.Stop();
		}
	}
}
