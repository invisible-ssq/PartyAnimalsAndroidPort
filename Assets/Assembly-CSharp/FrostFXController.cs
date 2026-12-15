using System.Collections;
using FMOD.Studio;
using UnityEngine;

[ExecuteInEditMode]
public class FrostFXController : MonoBehaviour
{
	public bool debugMode = false;

	public float frostRadiusDebug = 50.6f;

	public int centerIndexDebug;

	private float frostRadius = 50.6f;

	public float frostFalloffWidth = 4f;

	public float frostShiftDistance = 5f;

	public float frostShiftFalloffWidth = 1f;

	public string frozenSoundId;

	private int m_frostRadiusID;

	private int m_frostFalloffWidthID;

	private int m_frostShiftDistanceID;

	private int m_frostShiftFalloffWidthID;

	private int m_FrostCenterID;

	private float m_FrozenRadio;

	private EventInstance m_EventInstance;

	private const string kFrozenPercent = "FrozenPercent";

	private bool m_SoundCreateSucceed;

	private Transform m_YB35Transform;

	private Rigidbody m_YB35Rigidbody;

	public YB35FrozenForSync yb35FrozenForSync;

	public Transform frozenCenterA;

	public Transform frozenCenterB;

	public Transform frozenCenterC;

	public Transform frozenCenterD;

	private int m_centerIndex;

	private float smoothRadiusVel;

	private int centerIndex
	{
		get
		{
			return m_centerIndex;
		}
		set
		{
			if (value != m_centerIndex)
			{
				m_centerIndex = value;
				SetFrostCenter(value);
			}
		}
	}

	private void Start()
	{
		m_frostRadiusID = Shader.PropertyToID("_FrostOuterRadius");
		m_frostFalloffWidthID = Shader.PropertyToID("_FrostFalloffWidth");
		m_frostShiftDistanceID = Shader.PropertyToID("_FrostShiftDistance");
		m_frostShiftFalloffWidthID = Shader.PropertyToID("_FrostShiftFalloffWidth");
		m_FrostCenterID = Shader.PropertyToID("_FrostCenter");
		SetFrostCenter(centerIndex);
		m_YB35Transform = yb35FrozenForSync.transform;
		m_YB35Rigidbody = yb35FrozenForSync.GetComponent<Rigidbody>();
		StartCoroutine(CreateFrostSoundDelay());
	}

	private IEnumerator CreateFrostSoundDelay()
	{
		yield return new WaitForSeconds(2f);
		if (frozenSoundId != "" && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_SoundCreateSucceed = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(frozenSoundId, out m_EventInstance);
			if (m_SoundCreateSucceed)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_EventInstance, m_YB35Transform, m_YB35Rigidbody, "FrozenPercent", m_FrozenRadio);
			}
		}
		else
		{
			m_SoundCreateSucceed = false;
		}
	}

	public void SetFrostCenter(int index)
	{
		Transform transform = base.transform;
		switch (index)
		{
		case 0:
			transform.parent = frozenCenterA;
			transform.localPosition = Vector3.zero;
			break;
		case 1:
			transform.parent = frozenCenterB;
			transform.localPosition = Vector3.zero;
			break;
		case 2:
			transform.parent = frozenCenterC;
			transform.localPosition = Vector3.zero;
			break;
		case 3:
			transform.parent = frozenCenterD;
			transform.localPosition = Vector3.zero;
			break;
		}
	}

	private void Update()
	{
		centerIndex = yb35FrozenForSync.centerIndex;
		float num = (float)yb35FrozenForSync.radiusInt / 255f * YB35Frozen.maxRadius;
		frostRadius = Mathf.SmoothDamp(frostRadius, num, ref smoothRadiusVel, 0.3f);
		if (frostRadius >= num)
		{
			m_FrozenRadio = 1f - frostRadius / YB35Frozen.maxRadius;
		}
		else
		{
			m_FrozenRadio = 0f;
		}
		if (m_SoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_EventInstance, "FrozenPercent", m_FrozenRadio);
		}
		Shader.SetGlobalFloat(m_frostRadiusID, frostRadius);
		Shader.SetGlobalFloat(m_frostFalloffWidthID, frostFalloffWidth);
		Shader.SetGlobalFloat(m_frostShiftDistanceID, frostShiftDistance);
		Shader.SetGlobalFloat(m_frostShiftFalloffWidthID, frostShiftFalloffWidth);
		Shader.SetGlobalVector(m_FrostCenterID, base.transform.position);
	}

	private void OnDestroy()
	{
		if (m_SoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: true);
		}
	}

	private void OnDrawGizmos()
	{
		float num = frostRadius - frostShiftDistance - frostShiftFalloffWidth;
		float radius = frostRadius;
		float radius2 = num + frostFalloffWidth;
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, num);
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(base.transform.position, radius);
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(base.transform.position, radius2);
	}
}
