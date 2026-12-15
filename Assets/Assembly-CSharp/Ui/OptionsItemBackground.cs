using UnityEngine.UI;

namespace Ui;

public class OptionsItemBackground : SbBehaviour
{
	public Text text;

	private CustomEventEmitter m_CustomEventEmitter;

	protected override void Start()
	{
		base.Start();
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
	}

	public void PlayHover(bool selected)
	{
		if (m_CustomEventEmitter != null && m_CustomEventEmitter.hoverSound)
		{
			m_CustomEventEmitter.PlayHover(obj: true);
		}
	}
}
