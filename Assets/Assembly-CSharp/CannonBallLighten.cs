using DG.Tweening;
using UnityEngine;

public class CannonBallLighten : MonoBehaviour
{
	public Material x;

	public Material y;

	public Vector3 explosionPos;

	public float explosionForce;

	public float explosionRadius;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("CannonBallO") && base.name.StartsWith("TurnInPointO"))
		{
			explosionPos = other.GetComponent<Transform>().position;
			Collider[] array = Physics.OverlapSphere(explosionPos, 100f);
			Sequence s = DOTween.Sequence();
			s.AppendCallback(delegate
			{
				other.GetComponent<MeshRenderer>().material = x;
			});
			s.AppendInterval(3f);
			s.AppendCallback(delegate
			{
				other.GetComponent<Rigidbody>().isKinematic = true;
			});
			s.AppendInterval(0.5f);
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				Rigidbody rb2 = collider.GetComponent<Rigidbody>();
				s.AppendCallback(delegate
				{
					rb2.AddExplosionForce(explosionForce, other.transform.position, explosionRadius, 2.1f, ForceMode.Impulse);
				});
			}
			s.AppendInterval(0.1f);
			s.AppendCallback(delegate
			{
				other.GetComponent<Rigidbody>().isKinematic = false;
			});
		}
		if (!other.name.StartsWith("CannonBallB") || !base.name.StartsWith("TurnInPointB"))
		{
			return;
		}
		explosionPos = other.GetComponent<Transform>().position;
		Collider[] array3 = Physics.OverlapSphere(explosionPos, 100f);
		Sequence s2 = DOTween.Sequence();
		s2.AppendCallback(delegate
		{
			other.GetComponent<MeshRenderer>().material = x;
		});
		s2.AppendInterval(3f);
		s2.AppendCallback(delegate
		{
			other.GetComponent<Rigidbody>().isKinematic = true;
		});
		s2.AppendInterval(0.5f);
		Collider[] array4 = array3;
		foreach (Collider collider2 in array4)
		{
			Rigidbody rb = collider2.GetComponent<Rigidbody>();
			s2.AppendCallback(delegate
			{
				rb.AddExplosionForce(explosionForce, other.transform.position, explosionRadius, 2.1f, ForceMode.Impulse);
			});
		}
		s2.AppendInterval(0.1f);
		s2.AppendCallback(delegate
		{
			other.GetComponent<Rigidbody>().isKinematic = false;
		});
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("CannonBallO") && base.name.StartsWith("TurnInPointO"))
		{
			other.GetComponent<MeshRenderer>().material = y;
		}
		if (other.name.StartsWith("CannonBallB") && base.name.StartsWith("TurnInPointB"))
		{
			other.GetComponent<MeshRenderer>().material = y;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
