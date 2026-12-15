using UnityEngine;

namespace Ui;

public class UiBase : MonoBehaviour
{
	public enum UiType
	{
		Unknown,
		Background,
		Tip,
		Popup,
		Foreground
	}

	protected virtual UiType selfUiType => UiType.Unknown;

	protected virtual void Awake()
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.RegisterUi(selfUiType, base.gameObject);
	}

	protected virtual void OnDestroy()
	{
		if (SingletonMonoBehaviour<RootCanvas>.singleton != null)
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.UnregisterUi(selfUiType, base.gameObject);
		}
	}
}
