using System;
using System.Collections;
using System.Collections.Generic;
using RayFire;
using UnityEngine;

[AddComponentMenu("RayFire/Rayfire Bomb")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-bomb-component/")]
public class RayfireBomb : MonoBehaviour
{
	public enum RangeType
	{
		Spherical
	}

	public enum FadeType
	{
		Linear,
		Exponential,
		None
	}

	[Serializable]
	public class Projectile
	{
		public Vector3 positionPivot;

		public Vector3 positionClosest;

		public float fade;

		public Rigidbody rb;

		public RayfireRigid scrRigid;

		public Quaternion rotation;
	}

	[Header("Hidden")]
	[HideInInspector]
	public Transform transForm;

	[HideInInspector]
	public Vector3 bombPosition;

	[HideInInspector]
	public Vector3 explPosition;

	[HideInInspector]
	public Collider[] colliders = null;

	[HideInInspector]
	public List<Projectile> projectiles = new List<Projectile>();

	[HideInInspector]
	public List<Rigidbody> rigidbodies = new List<Rigidbody>();

	[Header("Range")]
	public RangeType rangeType = RangeType.Spherical;

	public FadeType fadeType = FadeType.Linear;

	public float range = 5f;

	[HideInInspector]
	public bool showGizmo = true;

	[Header("Impulse")]
	[Range(0f, 10f)]
	public float strength = 1f;

	[Range(0f, 100f)]
	public int variation = 50;

	[Range(0f, 90f)]
	public int chaos = 30;

	public bool forceByMass = true;

	public bool affectKinematic = false;

	[Header("Detonation")]
	public float heightOffset = 0f;

	public float delay = 0f;

	[Header("Damage")]
	public bool applyDamage = true;

	public float damageValue = 1f;

	[Header("Audio")]
	public bool play = false;

	[Range(0.01f, 30f)]
	public float volume = 1f;

	public AudioClip clip;

	[Header("Filters")]
	[HideInInspector]
	public int mask = -1;

	[HideInInspector]
	public string tagFilter = "Untagged";

	public RFExplosionEvent explosionEvent = new RFExplosionEvent();

	private void Awake()
	{
		DefineComponents();
		ClearLists();
	}

	private void DefineComponents()
	{
		transForm = GetComponent<Transform>();
	}

	public void CopyFrom(RayfireBomb scr)
	{
		rangeType = scr.rangeType;
		fadeType = scr.fadeType;
		range = scr.range;
		strength = scr.strength;
		variation = scr.variation;
		chaos = scr.chaos;
		forceByMass = scr.forceByMass;
		affectKinematic = scr.affectKinematic;
		heightOffset = scr.heightOffset;
		delay = scr.delay;
		applyDamage = scr.applyDamage;
		damageValue = scr.damageValue;
		clip = scr.clip;
		volume = scr.volume;
	}

	public void Explode(float delayLoc)
	{
		if (delayLoc == 0f)
		{
			Explode();
		}
		else if (delayLoc > 0f)
		{
			StartCoroutine(ExplodeCor());
		}
	}

	private IEnumerator ExplodeCor()
	{
		yield return new WaitForSeconds(delay);
		Explode();
	}

	private void Explode()
	{
		SetPositions();
		if (Setup() && (!SetRigidDamage() || Setup()))
		{
			SetForce();
			explosionEvent.InvokeLocalEvent(this);
			RFExplosionEvent.InvokeGlobalEvent(this);
			PlayAudio();
			if (!Application.isEditor)
			{
				ClearLists();
			}
		}
	}

	private void PlayAudio()
	{
		if (play && clip != null)
		{
			if (volume < 0f)
			{
				volume = 1f;
			}
			AudioSource.PlayClipAtPoint(clip, base.transform.position, volume);
		}
	}

	private bool Setup()
	{
		ClearLists();
		SetColliders();
		SetProjectiles();
		if (projectiles.Count == 0)
		{
			return false;
		}
		return true;
	}

	public void Restore()
	{
		foreach (Projectile projectile in projectiles)
		{
			if (projectile.rb != null)
			{
				projectile.rb.velocity = Vector3.zero;
				projectile.rb.angularVelocity = Vector3.zero;
				projectile.rb.transform.position = projectile.positionPivot;
				projectile.rb.transform.rotation = projectile.rotation;
			}
		}
	}

	private void ClearLists()
	{
		colliders = null;
		rigidbodies.Clear();
		projectiles.Clear();
	}

	private void SetPositions()
	{
		bombPosition = base.transform.position;
		explPosition = base.transform.position;
		if (heightOffset != 0f)
		{
			explPosition.y = bombPosition.y + heightOffset;
		}
	}

	private void SetColliders()
	{
		if (rangeType == RangeType.Spherical)
		{
			colliders = Physics.OverlapSphere(bombPosition, range, mask);
		}
	}

	private void SetProjectiles()
	{
		projectiles.Clear();
		Collider[] array = colliders;
		foreach (Collider collider in array)
		{
			if (!(tagFilter != "Untagged") || !(collider.tag != tagFilter))
			{
				Rigidbody attachedRigidbody = collider.attachedRigidbody;
				if (!(attachedRigidbody == null) && !rigidbodies.Contains(attachedRigidbody))
				{
					Projectile projectile = new Projectile();
					projectile.rb = attachedRigidbody;
					projectile.positionPivot = attachedRigidbody.transform.position;
					projectile.rotation = attachedRigidbody.transform.rotation;
					projectile.positionClosest = collider.bounds.ClosestPoint(transForm.position);
					projectile.fade = Fade(transForm.position, projectile.positionClosest);
					projectile.scrRigid = projectile.rb.GetComponent<RayfireRigid>();
					projectiles.Add(projectile);
					rigidbodies.Add(attachedRigidbody);
				}
			}
		}
	}

	private bool SetRigidDamage()
	{
		bool result = false;
		if (applyDamage && damageValue > 0f)
		{
			foreach (Projectile projectile in projectiles)
			{
				if (projectile.scrRigid != null && projectile.scrRigid.damage.enable)
				{
					bool flag = projectile.scrRigid.ApplyDamage(damageValue * projectile.fade, base.transform.position);
					result = true;
				}
			}
		}
		return result;
	}

	private void SetForce()
	{
		UnityEngine.Random.InitState(1);
		foreach (Projectile projectile in projectiles)
		{
			ForceMode mode = ForceMode.Impulse;
			if (!forceByMass)
			{
				mode = ForceMode.VelocityChange;
			}
			Vector3 vector = Vector(projectile);
			SetKinematic(projectile);
			float max = strength * (float)variation / 100f + strength;
			float num = UnityEngine.Random.Range(strength, max);
			float num2 = projectile.fade * num * 10f;
			projectile.rb.AddForce(vector * num2, mode);
			Vector3 angularVelocity = new Vector3(UnityEngine.Random.Range(-chaos, chaos), UnityEngine.Random.Range(-chaos, chaos), UnityEngine.Random.Range(-chaos, chaos));
			projectile.rb.angularVelocity = angularVelocity;
		}
	}

	private void SetKinematic(Projectile projectile)
	{
		if (affectKinematic && projectile.fade > 0f && projectile.rb.isKinematic)
		{
			if (projectile.scrRigid != null)
			{
				projectile.scrRigid.simulationType = SimType.Dynamic;
				projectile.scrRigid.physics.SetSimulationType(projectile.scrRigid);
			}
			else
			{
				projectile.rb.isKinematic = false;
			}
		}
	}

	private float Fade(Vector3 bombPos, Vector3 fragPos)
	{
		float num = 1f;
		if (fadeType == FadeType.Linear)
		{
			num = 1f - Vector3.Distance(bombPos, fragPos) / range;
		}
		else if (fadeType == FadeType.Exponential)
		{
			num = 1f - Vector3.Distance(bombPos, fragPos) / range;
			num *= num;
		}
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	private Vector3 Vector(Projectile projectile)
	{
		Vector3 result = Vector3.up;
		if (rangeType == RangeType.Spherical)
		{
			result = Vector3.Normalize(projectile.positionPivot - explPosition);
		}
		return result;
	}
}
