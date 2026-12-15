using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class OptionsBaseRoot : MonoBehaviour
{
	public virtual void Start()
	{
		InitState();
	}

	public virtual void InitState()
	{
	}

	public virtual void BackUpInitValue()
	{
	}

	public virtual void RevertToInitValue()
	{
	}

	public virtual void SaveValue()
	{
	}

	public virtual void ResetValue()
	{
	}

	public virtual void TweenAllItemToState()
	{
	}

	public virtual bool IsOptionValueChanged()
	{
		return false;
	}

	public virtual bool IsSettingValid()
	{
		return true;
	}

	public void OnFadeIn()
	{
		StartCoroutine(DelaySelect());
	}

	private IEnumerator DelaySelect()
	{
		yield return null;
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
		{
			DefaultSelectable.AutoNavigate();
		}
	}

	public virtual void OnFadeOut()
	{
		if (!(EventSystem.current == null) && !(EventSystem.current.currentSelectedGameObject == null))
		{
			EventSystem.current.SetSelectedGameObject(null);
			AutoNavigatePanel componentInParent = GetComponentInParent<AutoNavigatePanel>();
			if (componentInParent != null)
			{
				componentInParent.ClearLastSelected();
			}
		}
	}
}
