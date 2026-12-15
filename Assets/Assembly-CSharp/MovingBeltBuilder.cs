using System;
using System.Collections.Generic;
using UnityEngine;

public class MovingBeltBuilder : NetworkBehaviour, GreenBehaviour.IGreenBehaviour
{
	public GameObject[] beltUnits;

	public int beltLength;

	public float spinSpeed = 1f;

	private List<Rigidbody> m_BeltRbs = new List<Rigidbody>();

	private List<Vector2> m_StartPos = new List<Vector2>();

	[SyncField]
	public float runningTime = 0f;

	private bool m_Synced;

	private Vector3 m_OrigPos;

	private Vector3 m_OrigRot;

	private Vector3 m_Up;

	private Vector3 m_Forward;

	private Transform myTransform;

	public bool disableBottom = false;

	public void Awake()
	{
		myTransform = base.transform;
		m_OrigPos = myTransform.position;
		m_OrigRot = myTransform.eulerAngles;
		m_Up = myTransform.up;
		m_Forward = myTransform.forward;
		Rigidbody[] componentsInChildren = GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody rigidbody in componentsInChildren)
		{
			m_BeltRbs.Add(rigidbody);
			m_StartPos.Add(new Vector2(rigidbody.transform.localPosition.y, rigidbody.transform.localPosition.z));
		}
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			runningTime += GreenUtility.DeltaTime;
		}
		else
		{
			if (!(runningTime > 0f))
			{
				return;
			}
			CheckPeriodReached(runningTime);
			if (!m_Synced)
			{
				return;
			}
		}
		if (!disableBottom)
		{
			for (int i = 0; i < m_BeltRbs.Count; i++)
			{
				Rigidbody rigidbody = m_BeltRbs[i];
				float num = m_StartPos[i].x;
				float num2 = m_StartPos[i].y;
				if (rigidbody.transform.parent != null)
				{
					if (num2 <= (float)beltLength && num >= 1f)
					{
						num2 += GreenUtility.DeltaTime * 2f * spinSpeed;
						num = 1f;
						rigidbody.MovePosition(m_OrigPos + m_Forward * num2 + m_Up * num);
					}
					else if (num2 >= (float)beltLength && num >= -1f)
					{
						num -= GreenUtility.DeltaTime * spinSpeed;
						num2 = beltLength;
						rigidbody.MovePosition(m_OrigPos + m_Forward * (num2 + Mathf.Sin((num - 1f) * (float)Math.PI / -2f)) + m_Up * Mathf.Cos((num - 1f) * (float)Math.PI / -2f));
						rigidbody.MoveRotation(Quaternion.Euler(m_OrigRot + new Vector3((Mathf.Cos((num + 1f) * (float)Math.PI / -2f) + 1f) * 90f - 0f, 0f, 0f)));
					}
					else if (num2 >= (float)(-beltLength) && num <= -1f)
					{
						num2 -= GreenUtility.DeltaTime * 2f * spinSpeed;
						num = -1f;
						rigidbody.MovePosition(m_OrigPos + m_Forward * num2 + m_Up * num);
					}
					else if (num2 <= (float)(-beltLength) && num <= 1f)
					{
						num += GreenUtility.DeltaTime * spinSpeed;
						num2 = -beltLength;
						rigidbody.MovePosition(m_OrigPos + m_Forward * (num2 - Mathf.Sin((num - 1f) * (float)Math.PI / -2f)) + m_Up * Mathf.Cos((num - 1f) * (float)Math.PI / -2f));
						rigidbody.MoveRotation(Quaternion.Euler(m_OrigRot - new Vector3((num - 1f) * -90f + 0f, 0f, 0f)));
					}
				}
				m_StartPos[i] = new Vector2(num, num2);
			}
			return;
		}
		for (int j = 0; j < m_BeltRbs.Count; j++)
		{
			Rigidbody rigidbody2 = m_BeltRbs[j];
			float num3 = m_StartPos[j].x;
			float num4 = m_StartPos[j].y;
			if (rigidbody2.transform.parent != null)
			{
				if (num4 <= (float)beltLength && num3 >= 1f)
				{
					num4 += GreenUtility.DeltaTime * 2f * spinSpeed;
					num3 = 1f;
					rigidbody2.MovePosition(m_OrigPos + m_Forward * num4 + m_Up * num3);
				}
				else if (num4 >= (float)beltLength && num3 >= -1f)
				{
					num3 -= GreenUtility.DeltaTime * spinSpeed;
					num4 = beltLength;
					rigidbody2.gameObject.SetActive(value: true);
					rigidbody2.MovePosition(m_OrigPos + m_Forward * (num4 + Mathf.Sin((num3 - 1f) * (float)Math.PI / -2f)) + m_Up * Mathf.Cos((num3 - 1f) * (float)Math.PI / -2f));
					rigidbody2.MoveRotation(Quaternion.Euler(m_OrigRot + new Vector3((Mathf.Cos((num3 + 1f) * (float)Math.PI / -2f) + 1f) * 90f - 0f, 0f, 0f)));
				}
				else if (num4 >= (float)(-beltLength) && num3 <= -1f)
				{
					num4 -= GreenUtility.DeltaTime * 2f * spinSpeed;
					num3 = -1f;
					rigidbody2.gameObject.SetActive(value: false);
					rigidbody2.transform.position = m_OrigPos + m_Forward * num4 + m_Up * num3;
				}
				else if (num4 <= (float)(-beltLength) && num3 <= 1f)
				{
					num3 += GreenUtility.DeltaTime * spinSpeed;
					num4 = -beltLength;
					rigidbody2.gameObject.SetActive(value: true);
					rigidbody2.MovePosition(m_OrigPos + m_Forward * (num4 - Mathf.Sin((num3 - 1f) * (float)Math.PI / -2f)) + m_Up * Mathf.Cos((num3 - 1f) * (float)Math.PI / -2f));
					rigidbody2.MoveRotation(Quaternion.Euler(m_OrigRot - new Vector3((num3 - 1f) * -90f + 0f, 0f, 0f)));
				}
			}
			m_StartPos[j] = new Vector2(num3, num4);
		}
	}

	private void CheckPeriodReached(float time)
	{
		float num = 1f / (0.02f * spinSpeed) / 100f;
		float num2 = time % num;
		m_Synced |= num2 < GreenUtility.DeltaTime * 2f;
	}
}
