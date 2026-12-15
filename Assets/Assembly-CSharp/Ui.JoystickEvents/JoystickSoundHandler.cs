using UnityEngine;

namespace Ui.JoystickEvents;

public class JoystickSoundHandler
{
	private CustomEventEmitter m_CustomEventEmitter;

	public void Initialize(GameObject gameObject)
	{
		if (!(gameObject == null))
		{
			m_CustomEventEmitter = gameObject.GetComponent<CustomEventEmitter>();
		}
	}

	public void PlayRelease()
	{
		if (!(m_CustomEventEmitter == null) && m_CustomEventEmitter.releaseSound)
		{
			m_CustomEventEmitter.PlayRelease(obj: true);
		}
	}
}
