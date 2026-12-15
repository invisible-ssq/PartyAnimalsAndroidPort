using UnityEngine;

public class LaunchSmokeParticle : MonoBehaviour
{
	public ParticleSystem launchSmoke;

	public ParticleSystem rocketTail;

	public ParticleSystem holdSmoke;

	private float height = 9f;

	public float holdingParticleDelay = 1f;

	private bool isLaunching;

	private MissileSystem missle;

	private bool holdParticle;

	private float holdCd;

	private Rigidbody m_Rb;

	private void Start()
	{
		launchSmoke.Stop();
		holdSmoke.Stop();
		rocketTail.gameObject.SetActive(value: false);
		missle = base.transform.parent.parent.GetComponent<MissileSystem>();
		holdCd = holdingParticleDelay;
		m_Rb = base.transform.parent.GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (!holdParticle && missle.currentCoverStatus == MissileSystem.CoverStatus.Holding)
		{
			holdingParticleDelay -= Time.deltaTime;
		}
		if (holdingParticleDelay <= 0f)
		{
			holdSmoke.Play();
			holdParticle = true;
			holdingParticleDelay = holdCd;
		}
		if (missle.currentCoverStatus == MissileSystem.CoverStatus.Idle)
		{
			holdParticle = false;
			isLaunching = false;
		}
		if (!isLaunching && base.transform.position.y >= height && missle.currentCoverStatus != 0)
		{
			launchSmoke.Play();
			isLaunching = true;
		}
		if (base.transform.position.y < height)
		{
			rocketTail.gameObject.SetActive(value: false);
		}
		else if (missle.currentCoverStatus != 0 && m_Rb.velocity.magnitude <= 3f)
		{
			rocketTail.gameObject.SetActive(value: true);
		}
	}
}
