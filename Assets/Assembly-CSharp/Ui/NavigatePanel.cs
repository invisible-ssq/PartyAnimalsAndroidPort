using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public abstract class NavigatePanel : UIBehaviour
{
	public bool navigateInEnabled = true;

	public PanelNavigation navigationMode;

	private Canvas m_CachedCanvas;

	protected override void Start()
	{
		base.Start();
		m_CachedCanvas = GetComponentInParent<Canvas>();
	}

	public virtual NavigatePanel GetNavigatePanel()
	{
		return this;
	}

	public Camera GetRenderCamera()
	{
		if (m_CachedCanvas == null || m_CachedCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return m_CachedCanvas.worldCamera;
	}
}
