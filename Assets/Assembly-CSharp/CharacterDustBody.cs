using UnityEngine;

internal class CharacterDustBody : CharacterDustBase
{
	public GameObject dustParticle;

	private Vector3 selfWorldVelocity;

	private float emissionRateOverDis;

	private float maxEmissionRateOverDis;

	private ParticleSystem.EmissionModule pe;

	private Transform selfTransform;

	private Transform dustTransform;

	public LayerMask layerWithDust;

	private Rigidbody m_myRigidbody;

	private Collider _myCollider;

	private Vector3 lastFrameContactLocalPos;

	private Vector3 m_LastUpdatePosition;

	public Rigidbody myRigidbody
	{
		get
		{
			if (m_myRigidbody == null)
			{
				m_myRigidbody = GetComponent<Rigidbody>();
			}
			return m_myRigidbody;
		}
	}

	private Collider myCollider
	{
		get
		{
			if (_myCollider == null)
			{
				_myCollider = GetComponent<Collider>();
			}
			return _myCollider;
		}
	}

	private void Start()
	{
		selfTransform = base.transform;
		GameObject gameObject = Object.Instantiate(dustParticle, selfTransform);
		dustTransform = gameObject.transform;
		pe = gameObject.GetComponent<ParticleSystem>().emission;
		maxEmissionRateOverDis = pe.rateOverDistance.constant;
	}

	public override void CustomUpdate(float deltaTime)
	{
		pe.rateOverDistance = emissionRateOverDis;
		selfWorldVelocity = myRigidbody.velocity;
		if (emissionRateOverDis > 0f)
		{
			emissionRateOverDis -= maxEmissionRateOverDis * 8f * deltaTime;
		}
		else
		{
			emissionRateOverDis = 0f;
		}
		if (Vector3.Distance(m_LastUpdatePosition, dustTransform.position) > 5f)
		{
			emissionRateOverDis = 0f;
			pe.rateOverDistance = emissionRateOverDis;
		}
		m_LastUpdatePosition = dustTransform.position;
	}

	private void OnCollisionStay(Collision collision)
	{
		if (((1 << collision.gameObject.layer) & (int)layerWithDust) == 0)
		{
			return;
		}
		Bounds bounds = myCollider.bounds;
		bounds.Expand(0.02f);
		Vector3 vector = ((!bounds.Contains(collision.GetContact(0).point)) ? lastFrameContactLocalPos : (lastFrameContactLocalPos = base.transform.worldToLocalMatrix.MultiplyPoint(collision.GetContact(0).point)));
		Rigidbody rigidbody = collision.rigidbody;
		if (rigidbody != null)
		{
			float num = Vector3.Distance(selfWorldVelocity, rigidbody.GetPointVelocity(base.transform.localToWorldMatrix.MultiplyPoint(vector)));
			if (num > 8f)
			{
				if (num < 500f)
				{
					dustTransform.transform.localPosition = vector;
					emissionRateOverDis = maxEmissionRateOverDis;
				}
				else
				{
					emissionRateOverDis = 0f;
				}
			}
			return;
		}
		float magnitude = selfWorldVelocity.magnitude;
		if (magnitude > 8f)
		{
			if (magnitude < 500f)
			{
				dustTransform.transform.localPosition = vector;
				emissionRateOverDis = maxEmissionRateOverDis;
			}
			else
			{
				emissionRateOverDis = 0f;
			}
		}
	}
}
