using Character;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class ObserverDisplay : MonoBehaviour, CamTargetManager.ICamTargetChangeCallBacks
{
	public AutoStrText nameText;

	private MainController m_MainController;

	public CamTargetManager camTargetManager { get; set; }

	public void Start()
	{
		SetNameText(m_MainController);
		camTargetManager.AddCamCallbacks(this);
	}

	private void OnDestroy()
	{
		if (camTargetManager != null)
		{
			camTargetManager.RemoveCamCallback(this);
		}
	}

	private void UpdateTarget(MainController character)
	{
		m_MainController = character;
		SetNameText(m_MainController);
	}

	private void SetNameText(MainController mainController)
	{
		if (mainController != null)
		{
			nameText.text = HelperUtil.GetDisplayName(mainController);
		}
		else
		{
			nameText.text = ScriptLocalization.UI_Title.Overview;
		}
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnIsObservingChange(bool isObserving)
	{
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnObserveTargetChange(MainController newTarget)
	{
		UpdateTarget(newTarget);
	}
}
