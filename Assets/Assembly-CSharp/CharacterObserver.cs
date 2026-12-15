using System.Text;
using UnityEngine;

public class CharacterObserver : CharacterBase
{
	private CamTargetManager m_CamTargetManager;

	private string m_Client = string.Empty;

	private GamerInfo m_GamerInfo;

	public string clientId
	{
		get
		{
			if (gamerInfo != null)
			{
				m_Client = gamerInfo.accountId;
			}
			return m_Client;
		}
	}

	public GamerInfo gamerInfo
	{
		get
		{
			return m_GamerInfo;
		}
		set
		{
			if (m_GamerInfo != value)
			{
				m_GamerInfo = value;
				Debug.LogFormat("[CharacterObserver] new gamerInfo:{0} for CharacterObserver:{1}", (m_GamerInfo == null) ? "null" : m_GamerInfo.ToString(), this);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		base.player = new CharacterInputPlayer(0);
		if (SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.allCameras.Count > 0)
		{
			m_CamTargetManager = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].camTargetManager;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.characterObserver = this;
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddNewObserver(this);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode && m_CamTargetManager != null && m_CamTargetManager.characterBase == null)
		{
			m_CamTargetManager.characterBase = this;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveObserver(this);
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[gamerInfo:{0}", gamerInfo);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}
}
