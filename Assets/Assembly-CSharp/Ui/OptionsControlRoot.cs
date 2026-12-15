using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine;

namespace Ui;

public class OptionsControlRoot : OptionsBaseRoot
{
	public interface IConflictFoundCallbacks
	{
		void OnConflictFound(bool isConflict);
	}

	public OptionsItemSwitchSlider mouseSensitivity;

	public GamepadActionInputMask inputMask;

	public GameObject remappingTipGo;

	private InputMapper m_InputMapper = new InputMapper();

	private bool m_IsMapSucceed;

	private bool m_IsButtonConflict;

	private List<GamepadActionChanger> m_ActionChangers = new List<GamepadActionChanger>();

	private List<GamepadActionListeningEffect> m_ListeningEffects = new List<GamepadActionListeningEffect>();

	private List<string> m_ActionChangerIdentifierNames = new List<string>();

	private float m_InitMouseSensitivity;

	private HashSet<IConflictFoundCallbacks> m_ConflictFoundCallbackses = new HashSet<IConflictFoundCallbacks>();

	public void AddConflictFoundCallbacks(IConflictFoundCallbacks callbacks)
	{
		m_ConflictFoundCallbackses.Add(callbacks);
	}

	public void RemoveConflictFoundCallbacks(IConflictFoundCallbacks callbacks)
	{
		m_ConflictFoundCallbackses.Remove(callbacks);
	}

	public override void InitState()
	{
		base.InitState();
		mouseSensitivity.SetValue(SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.mouseSensitivityMultiplier);
		SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.ClearTempData();
	}

	public override void RevertToInitValue()
	{
		base.RevertToInitValue();
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && SingletonMonoBehaviour<GamepadManager>.singleton.dataStore != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.RevertControllerMap();
		}
	}

	public override void BackUpInitValue()
	{
		base.BackUpInitValue();
		m_InitMouseSensitivity = SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.mouseSensitivityMultiplier;
	}

	public override void SaveValue()
	{
		base.SaveValue();
		Joystick controller = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastActiveJoystick() ?? SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstUsingJoystick();
		SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SaveControllerMaps(controller);
		SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SaveSensitivity(mouseSensitivity.GetValue());
	}

	public override void ResetValue()
	{
		base.ResetValue();
		SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.Clear();
		foreach (GamepadActionChanger actionChanger in m_ActionChangers)
		{
			actionChanger.ChangeGamepadIcons();
		}
		CheckConflict();
		mouseSensitivity.SetValue(1f);
	}

	public override bool IsOptionValueChanged()
	{
		return SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.IsGamepadDataChanged() || Mathf.Abs(m_InitMouseSensitivity - mouseSensitivity.GetValue()) > 0.05f;
	}

	private void Awake()
	{
		m_InputMapper.options.allowKeyboardKeysWithModifiers = false;
		m_InputMapper.options.ignoreMouseXAxis = true;
		m_InputMapper.options.ignoreMouseYAxis = true;
		m_InputMapper.InputMappedEvent += OnInputMapped;
		m_InputMapper.ConflictFoundEvent += OnConflictFound;
		m_InputMapper.ErrorEvent += OnError;
		m_InputMapper.StoppedEvent += OnStopped;
		m_InputMapper.StartedEvent += OnStart;
		ReInput.controllers.AddLastActiveControllerChangedDelegate(LastActiveControllerChanged);
		if (inputMask != null)
		{
			inputMask.SetInputMapper(m_InputMapper);
		}
	}

	private void OnDestroy()
	{
		if (ReInput.isReady)
		{
			ReInput.controllers.RemoveLastActiveControllerChangedDelegate(LastActiveControllerChanged);
		}
		if (m_InputMapper != null && m_InputMapper.status == InputMapper.Status.Listening)
		{
			m_InputMapper.Stop();
		}
	}

	private void OnEnable()
	{
		if (inputMask != null)
		{
			inputMask.gameObject.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		if (inputMask != null)
		{
			inputMask.gameObject.SetActive(value: false);
		}
	}

	private void OnStart(InputMapper.StartedEventData data)
	{
		if (inputMask != null)
		{
			inputMask.StopDelayCancel();
			inputMask.gameObject.SetActive(value: true);
		}
	}

	private void OnInputMapped(InputMapper.InputMappedEventData data)
	{
		Debug.Log("Remapping succeed");
		if (data != null && data.actionElementMap != null && data.actionElementMap.controllerMap != null)
		{
			Controller controller = data.actionElementMap.controllerMap.controller;
			if (controller != null)
			{
				SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SaveTempMap(controller.type);
			}
		}
		m_IsMapSucceed = true;
		if (inputMask != null)
		{
			inputMask.OnInputMapped();
		}
	}

	private void OnError(InputMapper.ErrorEventData obj)
	{
		Debug.Log("Remapping listening error " + obj.message);
	}

	private void OnConflictFound(InputMapper.ConflictFoundEventData data)
	{
		Debug.Log("Remapping conflict ");
		foreach (ElementAssignmentConflictInfo conflict in data.conflicts)
		{
			if (conflict.actionId == 71)
			{
				data.responseCallback(InputMapper.ConflictResponse.Ignore);
				return;
			}
		}
		data.responseCallback(InputMapper.ConflictResponse.Add);
	}

	private void OnCanceled(InputMapper.CanceledEventData obj)
	{
		Debug.Log("Remapping listening cancel " + obj.message);
	}

	private void OnStopped(InputMapper.StoppedEventData data)
	{
		Debug.Log("Remapping listening stopped");
		foreach (GamepadActionChanger actionChanger in m_ActionChangers)
		{
			actionChanger.OnInputStopped(m_IsMapSucceed);
		}
		if (m_IsMapSucceed)
		{
			foreach (GamepadActionChanger actionChanger2 in m_ActionChangers)
			{
				actionChanger2.ChangeGamepadIcons();
			}
		}
		if (inputMask != null)
		{
			inputMask.DelayCancel();
		}
		if (m_IsMapSucceed)
		{
			m_IsMapSucceed = false;
			CheckConflict();
		}
	}

	public InputMapper GetInputMapper()
	{
		return m_InputMapper;
	}

	public void AddActionChanger(GamepadActionChanger actionChanger)
	{
		m_ActionChangers.Add(actionChanger);
	}

	private void LastActiveControllerChanged(Controller controller)
	{
		foreach (GamepadActionChanger actionChanger in m_ActionChangers)
		{
			actionChanger.OnControllerChanged(controller);
		}
	}

	public void AddListeningEffect(GamepadActionListeningEffect effect)
	{
		m_ListeningEffects.Add(effect);
	}

	public void ShowItemMask(GamepadActionListeningEffect effect)
	{
		for (int i = 0; i < m_ListeningEffects.Count; i++)
		{
			if (effect != m_ListeningEffects[i])
			{
				m_ListeningEffects[i].FadeInMask();
			}
		}
	}

	public void HideAllItemMask()
	{
		Debug.LogFormat("[OptionsControlRoot] HideAllItemMask");
		for (int i = 0; i < m_ListeningEffects.Count; i++)
		{
			m_ListeningEffects[i].FadeOutMask();
		}
	}

	public void CheckConflict()
	{
		m_ActionChangerIdentifierNames.Clear();
		foreach (GamepadActionChanger actionChanger in m_ActionChangers)
		{
			m_ActionChangerIdentifierNames.Add((actionChanger.icon == null) ? string.Empty : actionChanger.icon.identifierName);
		}
		IEnumerable<string> source = from v in m_ActionChangerIdentifierNames
			group v by v into v
			where v.Count() > 1 && !string.IsNullOrEmpty(v.Key)
			select v.Key;
		m_IsButtonConflict = false;
		for (int i = 0; i < m_ActionChangerIdentifierNames.Count; i++)
		{
			bool flag = source.Contains(m_ActionChangerIdentifierNames[i]);
			m_ActionChangers[i].SetConflictState(flag);
			if (flag)
			{
				m_IsButtonConflict = true;
			}
		}
		foreach (IConflictFoundCallbacks conflictFoundCallbackse in m_ConflictFoundCallbackses)
		{
			conflictFoundCallbackse.OnConflictFound(m_IsButtonConflict);
		}
	}

	public override bool IsSettingValid()
	{
		return !m_IsButtonConflict;
	}

	public void ShowRemappingTip(Vector3 position)
	{
		if (remappingTipGo != null)
		{
			remappingTipGo.SetActive(value: true);
			Vector3 localPosition = base.transform.InverseTransformPoint(position);
			localPosition.y += -50f;
			remappingTipGo.transform.localPosition = localPosition;
		}
	}

	public void HideRemappingTip()
	{
		if (remappingTipGo != null)
		{
			remappingTipGo.SetActive(value: false);
		}
	}
}
