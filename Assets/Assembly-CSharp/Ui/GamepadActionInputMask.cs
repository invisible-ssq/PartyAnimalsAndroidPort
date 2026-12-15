using System.Collections;
using Rewired;
using Ui.JoystickEvents;
using UnityEngine;

namespace Ui;

public class GamepadActionInputMask : IgnoreUiEvents
{
	private CustomEventEmitter m_CustomEventEmitter;

	private IEnumerator m_DelayCancel;

	private InputMapper m_InputMapper;

	public void SetInputMapper(InputMapper inputMapper)
	{
		m_InputMapper = inputMapper;
	}

	protected override void Awake()
	{
		base.Awake();
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
	}

	private void Update()
	{
		if (KMInput.GetKeyDown(KeyCode.Escape) && m_InputMapper != null)
		{
			m_InputMapper.Stop();
		}
	}

	public void DelayCancel()
	{
		if (!base.gameObject.activeSelf)
		{
			Cancel();
			return;
		}
		m_DelayCancel = InternalDelayCancel();
		StartCoroutine(m_DelayCancel);
	}

	public void StopDelayCancel()
	{
		if (m_DelayCancel != null)
		{
			StopCoroutine(m_DelayCancel);
			m_DelayCancel = null;
		}
	}

	public void OnInputMapped()
	{
		if (m_CustomEventEmitter != null && m_CustomEventEmitter.releaseSound)
		{
			m_CustomEventEmitter.PlayRelease(obj: true);
		}
	}

	private void Cancel()
	{
		base.gameObject.SetActive(value: false);
	}

	private IEnumerator InternalDelayCancel()
	{
		yield return new WaitForSeconds(0.2f);
		Cancel();
		m_DelayCancel = null;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AutoCreateSingleton<GamepadIconHintManager>.singleton.DisplayRemappingHint(show: true);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		AutoCreateSingleton<GamepadIconHintManager>.singleton.DisplayRemappingHint(show: false);
	}
}
