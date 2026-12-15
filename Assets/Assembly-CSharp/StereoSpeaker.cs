using Character;
using UnityEngine;

public class StereoSpeaker : NetworkBehaviour
{
	public GameObject Speaker01;

	public GameObject Speaker02;

	public float ShockwaveTweak;

	[SyncField]
	public float ScaleChanged;

	[SyncField]
	public float TimePeriod;

	public bool isSinging;

	public AnimationCurve SoundWave01;

	private void Awake()
	{
		isSinging = false;
	}

	private void Update()
	{
		if (TimePeriod > 0f)
		{
			TimePeriod -= Time.deltaTime;
		}
		else if (TimePeriod <= 0f && isSinging)
		{
			TimePeriod = 0.25f;
		}
		if (ShockwaveTweak > 0.5f)
		{
			ShockwaveTweak -= Time.deltaTime;
		}
		ScaleChanged = SoundWave01.Evaluate(TimePeriod) * 0.1f;
		Speaker01.transform.localScale = new Vector3(1f + ScaleChanged, 1f + ScaleChanged, 1f + ScaleChanged);
		Speaker02.transform.localScale = new Vector3(1f + ScaleChanged, 1f + ScaleChanged, 1f + ScaleChanged);
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().AddForce(base.transform.forward * SoundWave01.Evaluate(TimePeriod) * ShockwaveTweak, ForceMode.Impulse);
		}
		if (other != null && other.name.StartsWith("GreenHead") && ShockwaveTweak > 5f)
		{
			other.GetComponentInParent<MainController>().InstantKnockOut();
		}
	}
}
