using System;
using System.Collections;
using MeshSlowMotion;
using Recreate.Scripts.Core.Managers;
using UnityEngine;

namespace Recreate.Scripts.Character;

public class SimulateHeadMove : MonoBehaviour
{
	public AnimationCurve curve;

	public float moveX;

	public float moveY;

	public bool jump;

	public int ping;

	public float maxBackDuration = 0.2f;

	private Transform m_ChestTransform;

	private float m_BackDuration;

	private float m_maxIdleDuration = 0.5f;

	private float m_IdleDuration;

	private float m_DegreeHipToInput;

	private float m_DegreeHeadToMaxHead;

	private float m_DegreeHeadToMaxHeadLastTime;

	private bool m_IsClockWise;

	private float m_Step;

	private bool m_RestoreStarted;

	private Vector3 m_InputProjected;

	private Vector3 m_ChestForwardProjected;

	private Quaternion m_SimLocalRotation;

	private IEnumerator m_NodCoroutine;

	private Transform m_HeadTransform;

	private bool m_IsNodding;

	private Vector3 m_MaxHeadDire;

	private Vector3 m_HeadUpward;

	private float m_MaxHeadRotateDegree;

	private bool m_IsRotateHeadLogged;

	private void Awake()
	{
		try
		{
			m_ChestTransform = base.transform.parent;
		}
		catch (NullReferenceException ex)
		{
			Debug.LogErrorFormat("[SimulateHeadMove] Do not support current skeleton/skin.", ex);
			UnityEngine.Object.Destroy(this);
		}
		m_HeadTransform = base.transform.GetChild(0);
		curve = SingletonMonoBehaviour<CurveManager>.singleton.SimulateHeadMoveCurve;
	}

	private void Update()
	{
		Vector3 vector = CalculateInputDirection();
		m_HeadUpward = -base.transform.right;
		m_InputProjected = Vector3.ProjectOnPlane(vector, m_HeadUpward);
		m_ChestForwardProjected = Vector3.ProjectOnPlane(m_ChestTransform.forward, m_HeadUpward);
		m_DegreeHipToInput = Vector3.SignedAngle(m_ChestForwardProjected, m_InputProjected, m_HeadUpward);
		m_MaxHeadRotateDegree = curve[curve.length - 1].time;
		if (Math.Abs(m_DegreeHipToInput) > m_MaxHeadRotateDegree)
		{
			float angle = ((m_DegreeHipToInput > 0f) ? m_MaxHeadRotateDegree : (0f - m_MaxHeadRotateDegree));
			m_MaxHeadDire = Quaternion.AngleAxis(angle, m_HeadUpward) * m_ChestForwardProjected;
		}
		else
		{
			m_MaxHeadDire = m_InputProjected;
		}
		m_DegreeHeadToMaxHead = Vector3.SignedAngle(base.transform.forward, m_MaxHeadDire, m_HeadUpward);
		if (m_IdleDuration < m_maxIdleDuration)
		{
			if (Math.Abs(moveX) < float.Epsilon && Math.Abs(moveY) < float.Epsilon && !jump)
			{
				m_IdleDuration += Time.deltaTime;
				m_RestoreStarted = false;
			}
			else
			{
				m_IdleDuration = 0f;
			}
			return;
		}
		if (jump && !m_IsNodding && !m_RestoreStarted)
		{
			NodHead();
		}
		if ((Math.Abs(moveX) > float.Epsilon || Math.Abs(moveY) > float.Epsilon) && Math.Abs(m_DegreeHipToInput) < 170f && !m_IsNodding && !m_RestoreStarted)
		{
			if (!m_IsRotateHeadLogged)
			{
				Debug.LogFormat("[SimulateHeadMove] start to rotate head");
				m_IsRotateHeadLogged = true;
			}
			RotateHead();
		}
		else if ((base.transform.localRotation != Quaternion.identity && !m_IsNodding) || m_RestoreStarted)
		{
			RestoreHead();
		}
	}

	private void NodHead()
	{
		if (!(m_HeadTransform.localRotation.eulerAngles.y >= 15f) && !m_IsNodding)
		{
			StartCoroutine(GetNodeHeadCoroutine());
			m_IsNodding = true;
		}
	}

	private void RotateHead()
	{
		m_Step = curve.Evaluate((Math.Abs(m_DegreeHeadToMaxHead) >= m_MaxHeadRotateDegree) ? m_MaxHeadRotateDegree : Math.Abs(m_DegreeHeadToMaxHead));
		m_Step *= Time.timeScale;
		if (SlowMotionManager.Singleton != null)
		{
			m_Step *= SlowMotionManager.Singleton.step;
		}
		m_IsClockWise = m_DegreeHeadToMaxHead >= 0f;
		if (m_DegreeHeadToMaxHeadLastTime != 0f && Math.Sign(m_DegreeHeadToMaxHeadLastTime) != Math.Sign(m_DegreeHeadToMaxHead))
		{
			m_RestoreStarted = true;
			return;
		}
		m_DegreeHeadToMaxHeadLastTime = m_DegreeHeadToMaxHead;
		if (m_Step > Math.Abs(m_DegreeHeadToMaxHead))
		{
			m_Step = Math.Abs(m_DegreeHeadToMaxHead);
			m_RestoreStarted = true;
		}
		base.transform.RotateAround(base.transform.position, m_HeadUpward, m_IsClockWise ? m_Step : (0f - m_Step));
		m_SimLocalRotation = base.transform.localRotation;
	}

	private void RestoreHead()
	{
		m_BackDuration += Time.deltaTime;
		if (m_BackDuration >= maxBackDuration)
		{
			m_BackDuration = maxBackDuration;
			base.transform.localRotation = Quaternion.identity;
		}
		else
		{
			base.transform.localRotation = Quaternion.Slerp(m_SimLocalRotation, Quaternion.identity, m_BackDuration / maxBackDuration);
		}
		if (base.transform.localRotation == Quaternion.identity)
		{
			m_IdleDuration = 0f;
			m_BackDuration = 0f;
			m_IsRotateHeadLogged = false;
			m_RestoreStarted = false;
			m_DegreeHeadToMaxHeadLastTime = 0f;
		}
	}

	private IEnumerator GetNodeHeadCoroutine()
	{
		while (base.transform.localRotation.eulerAngles.y < 30f)
		{
			m_Step = curve.Evaluate(m_MaxHeadRotateDegree - base.transform.localRotation.eulerAngles.y);
			base.transform.RotateAround(base.transform.position, base.transform.up, m_Step);
			yield return null;
		}
		m_SimLocalRotation = base.transform.localRotation;
		m_IsNodding = false;
		m_RestoreStarted = true;
	}

	private Vector3 CalculateInputDirection()
	{
		return new Vector3(moveX, 0f, moveY);
	}
}
