using DG.Tweening;
using UnityEngine;

namespace Suyi;

public class PowerSocket : MonoBehaviour
{
	public bool NeedToJointConnect;

	public float BreakForce = 2000f;

	public Renderer[] ElectrifiedRenderer;

	public ElectricStates[] ElectrifiedEntities;

	private bool m_IsPluggedIn;

	private Transform m_Plug;

	public bool IsPluggedIn => m_IsPluggedIn;

	private void OnTriggerEnter(Collider other)
	{
		if (!m_IsPluggedIn && other.name.ToLower().Contains("plug"))
		{
			m_Plug = other.transform;
			m_IsPluggedIn = true;
			Renderer[] electrifiedRenderer = ElectrifiedRenderer;
			foreach (Renderer renderer in electrifiedRenderer)
			{
				renderer.material.DOColor(Color.blue, 0f);
			}
			ElectricStates[] electrifiedEntities = ElectrifiedEntities;
			foreach (ElectricStates electricStates in electrifiedEntities)
			{
				electricStates.IsElectrified = true;
			}
			if (NeedToJointConnect)
			{
				FixedJoint fixedJoint = base.gameObject.AddComponent<FixedJoint>();
				fixedJoint.connectedBody = other.GetComponent<Rigidbody>();
				fixedJoint.breakForce = BreakForce;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (m_IsPluggedIn && other.transform == m_Plug && !NeedToJointConnect)
		{
			Renderer[] electrifiedRenderer = ElectrifiedRenderer;
			foreach (Renderer renderer in electrifiedRenderer)
			{
				renderer.material.DOColor(Color.red, 0f);
			}
			ElectricStates[] electrifiedEntities = ElectrifiedEntities;
			foreach (ElectricStates electricStates in electrifiedEntities)
			{
				electricStates.IsElectrified = false;
			}
			m_Plug = null;
			m_IsPluggedIn = false;
		}
	}

	private void OnJointBreak(float breakForce)
	{
		m_IsPluggedIn = false;
		m_Plug = null;
	}
}
