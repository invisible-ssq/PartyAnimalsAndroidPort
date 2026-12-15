using System.Linq;
using Character;
using UnityEngine;

public class NameTagBehaviour : PropGrabMonitor, MainController.ICharacterHealthCallbacks
{
	private FixedJoint m_FixedJoint;

	public MainController tagOwner;

	private void Start()
	{
		m_FixedJoint = GetComponent<FixedJoint>();
	}

	protected override void OnCharacterGrab(MainController mainController)
	{
		if (!(m_FixedJoint == null))
		{
			m_FixedJoint.breakForce = 2000f;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		if (!(m_FixedJoint == null) && m_GrabbingChars.Count == 0)
		{
			m_FixedJoint.breakForce = float.PositiveInfinity;
		}
	}

	private void OnJointBreak(float breakForce)
	{
		tagOwner.InstantKnockOut();
		SingletonMonoBehaviour<NameTagController>.singleton.charWithNameTag.Remove(tagOwner);
		SingletonMonoBehaviour<NameTagController>.singleton.TagRipped(m_GrabbingChars.Keys.ToList()[m_GrabbingChars.Count - 1]);
		tagOwner.physicCharacterController.AllBodyParts.Remove(base.gameObject);
	}

	public void OnPlayerDead(MainController mainController)
	{
	}

	public void OnPlayerRevived(MainController mainController)
	{
		base.transform.SetParent(tagOwner.rigidbodyChestTransform);
		base.transform.localPosition = new Vector3(0f, 0.3f, -0.2f);
		base.transform.localEulerAngles = new Vector3(100f, 0f, 0f);
		base.transform.SetParent(null);
		if (m_FixedJoint == null)
		{
			m_FixedJoint = base.gameObject.AddComponent<FixedJoint>();
		}
		m_FixedJoint.connectedBody = tagOwner.chestRigidbody;
		tagOwner.physicCharacterController.AllBodyParts.Add(base.gameObject);
		SingletonMonoBehaviour<NameTagController>.singleton.charWithNameTag.Add(mainController);
	}
}
