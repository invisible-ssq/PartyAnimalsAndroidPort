using UnityEngine;

public class GearAnimationController : MonoBehaviour
{
	public GameObject gate1;

	public GameObject gate2;

	private Animator gearAnimation;

	private void Start()
	{
		gearAnimation = GetComponent<Animator>();
	}

	private void Update()
	{
		gearAnimation.Play("Take 001", -1, 0.36f + GetPlayBackTime() * 0.28f);
	}

	private float GetPlayBackTime()
	{
		return ((gate1.transform.position.x + 8.61f) / 17.37f + (8.78f - gate2.transform.position.x) / 17.37f) / 2f;
	}
}
