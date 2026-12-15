using System.Collections;
using System.Collections.Generic;
using Rewired;
using Ui.GamepadIcon;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public abstract class GamepadActionChanger : SbBehaviour
{
	public string categoryName = "Default";

	public string actionName;

	public AxisRange axisRange;

	public Ui.GamepadIcon.GamepadIcon icon;

	public bool disableChange;

	public GamepadActionListeningEffect listeningEffect;

	public Image conflictImage;

	protected OptionsControlRoot m_OptionsControlRoot;

	protected InputMapper m_InputMapper;

	protected ControllerMap m_ControllerMap;

	protected int m_CategoryId;

	protected InputAction m_Action;

	protected List<ActionElementMap> m_CachedMaps = new List<ActionElementMap>();

	protected bool m_IsListening;

	protected Player m_Player;

	protected override void Start()
	{
		base.Start();
		m_Player = ReInput.players.SystemPlayer;
		Setup();
		ChangeGamepadIcons();
	}

	protected virtual void Setup()
	{
		m_Action = ReInput.mapping.GetAction(actionName);
		m_CategoryId = ReInput.mapping.GetMapCategoryId(categoryName);
		m_OptionsControlRoot = GetComponentInParent<OptionsControlRoot>();
		m_InputMapper = m_OptionsControlRoot.GetInputMapper();
		m_OptionsControlRoot.AddActionChanger(this);
	}

	public virtual void ChangeGamepadIcons()
	{
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		if (!disableChange)
		{
			if (m_InputMapper.status != 0)
			{
				Debug.LogError("Input mapper status error");
			}
			else
			{
				StartCoroutine(CreateInputListener());
			}
		}
	}

	private IEnumerator CreateInputListener()
	{
		yield return null;
		m_ControllerMap = GetCurrentControllerMap();
		ListenInput();
	}

	protected virtual ControllerMap GetCurrentControllerMap()
	{
		return null;
	}

	protected void ListenInput()
	{
		if (m_ControllerMap == null)
		{
			SetSelected(selected: false);
			return;
		}
		m_CachedMaps = GetElementMaps(m_ControllerMap);
		InputAction action = m_Action;
		InputMapper.Context context = new InputMapper.Context
		{
			actionId = action.id,
			actionRange = axisRange,
			controllerMap = m_ControllerMap
		};
		if (m_CachedMaps.Count > 0)
		{
			context.actionElementMapToReplace = m_CachedMaps[0];
		}
		Debug.LogFormat("[Gamepad remapper] Listening for {0} on controller {1}", action.name, m_ControllerMap.controller.name);
		m_InputMapper.Start(context);
		m_IsListening = true;
		if (listeningEffect != null)
		{
			listeningEffect.OnListeningStart();
		}
		m_OptionsControlRoot.ShowRemappingTip(base.transform.position);
		SetSelected(selected: true);
	}

	protected List<ActionElementMap> GetElementMaps(ControllerMap controllerMap)
	{
		m_CachedMaps.Clear();
		if (controllerMap == null)
		{
			return m_CachedMaps;
		}
		InputAction action = m_Action;
		foreach (ActionElementMap allMap in controllerMap.AllMaps)
		{
			if (allMap.actionId != action.id)
			{
				continue;
			}
			if (action.type == InputActionType.Button)
			{
				m_CachedMaps.Add(allMap);
				continue;
			}
			if (axisRange == AxisRange.Full)
			{
				if (allMap.axisType == AxisType.Split || allMap.elementType == ControllerElementType.Button)
				{
					continue;
				}
			}
			else if ((allMap.axisContribution != 0 && axisRange == AxisRange.Positive) || (allMap.axisContribution != Pole.Negative && axisRange == AxisRange.Negative))
			{
				continue;
			}
			m_CachedMaps.Add(allMap);
		}
		return m_CachedMaps;
	}

	public virtual void OnControllerChanged(Controller controller)
	{
	}

	public virtual void OnInputStopped(bool isSucceed)
	{
		if (m_IsListening)
		{
			m_OptionsControlRoot.HideRemappingTip();
		}
		if (m_IsListening && listeningEffect != null)
		{
			listeningEffect.OnListeningStop();
		}
		if (m_IsListening)
		{
			SetSelected(selected: false);
		}
		m_IsListening = false;
	}

	public void SetConflictState(bool isConflict)
	{
		if (conflictImage != null)
		{
			Color color = conflictImage.color;
			color.a = (isConflict ? 1f : 0f);
			conflictImage.color = color;
		}
	}
}
