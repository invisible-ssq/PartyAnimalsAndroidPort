using Recreate.Effect;
using UnityEngine;

public class CommonEffectManager : SingletonMonoBehaviour<CommonEffectManager>, CharacterListManager.IAllControlledCharacterDeadCallbacks
{
	private bool m_AllCharactersDead;

	private DeadGrayscaleFsm m_DeadGrayscaleFsm;

	private void Start()
	{
		Camera unityCamera = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].unityCamera;
		if (unityCamera != null)
		{
			CameraGreyController component = unityCamera.GetComponent<CameraGreyController>();
			if (component != null)
			{
				m_DeadGrayscaleFsm = new DeadGrayscaleFsm(component);
			}
			SingletonMonoBehaviour<CharacterListManager>.singleton.AddAllControlledCharacterDeadCallback(this);
		}
	}

	private void Update()
	{
		m_DeadGrayscaleFsm?.Update(m_AllCharactersDead);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveAllControlledCharacterDeadCallback(this);
		}
	}

	void CharacterListManager.IAllControlledCharacterDeadCallbacks.OnAllControlledCharacterDead(bool isDead)
	{
		m_AllCharactersDead = isDead;
	}
}
