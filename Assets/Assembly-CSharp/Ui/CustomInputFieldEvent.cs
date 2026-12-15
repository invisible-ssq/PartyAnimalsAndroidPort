using UnityEngine;

namespace Ui;

public class CustomInputFieldEvent : MonoBehaviour
{
	public CustomEventEmitter m_SubmitEventEmitter;

	public CustomEventEmitter m_ClearEventEmitter;

	public void OnSubmit()
	{
		if (m_SubmitEventEmitter != null && m_SubmitEventEmitter.releaseSound)
		{
			m_SubmitEventEmitter.PlayRelease(obj: true);
		}
	}

	public void OnClear()
	{
		if (m_ClearEventEmitter != null && m_ClearEventEmitter.releaseSound)
		{
			m_ClearEventEmitter.PlayRelease(obj: true);
		}
	}
}
