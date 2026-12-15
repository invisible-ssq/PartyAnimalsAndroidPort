using Character;
using UnityEngine;

namespace Suyi;

public class GrabWeightCheat : PropGrabMonitor
{
	public float NormalWeight = 10f;

	public float GrabbedWeight = 1f;

	private Rigidbody m_Rigidbody;

	protected override void OnCharacterGrab(MainController mainController)
	{
		base.OnCharacterGrab(mainController);
		if (IsGrabbedBySomeone())
		{
			m_Rigidbody.mass = GrabbedWeight;
		}
	}

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		base.OnCharacterGrabBothHand(mainController);
		if (IsGrabbedBySomeone())
		{
			m_Rigidbody.mass = GrabbedWeight;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		base.OnCharacterUngrab(mainController);
		if (!IsGrabbedBySomeone())
		{
			m_Rigidbody.mass = NormalWeight;
		}
	}

	private void Awake()
	{
		m_Rigidbody = GetComponentInParent<Rigidbody>();
	}
}
