using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class TreasureDescriptor : iDescriptor, IComparable<TreasureDescriptor>
{
	private int m_LocalId;

	private Vector3 m_Positiion;

	private Vector3 m_Forward;

	private float m_Assessment;

	private List<ICfPlayerContext> m_Owners = new List<ICfPlayerContext>();

	public Bounds bounds;

	public int Id
	{
		get
		{
			return m_LocalId;
		}
		set
		{
			m_LocalId = value;
		}
	}

	public Vector3 Position
	{
		get
		{
			return m_Positiion;
		}
		set
		{
			m_Positiion = value;
		}
	}

	public Vector3 Forward
	{
		get
		{
			return m_Forward;
		}
		set
		{
			m_Forward = value;
		}
	}

	public float Assessment
	{
		get
		{
			return m_Assessment;
		}
		set
		{
			m_Assessment = value;
		}
	}

	public List<ICfPlayerContext> Owners
	{
		get
		{
			return m_Owners;
		}
		set
		{
			m_Owners = value;
		}
	}

	public int CompareTo(TreasureDescriptor other)
	{
		return (other.Id != Id) ? (-1) : 0;
	}

	public override int GetHashCode()
	{
		return m_LocalId;
	}

	public Vector3 GetClosestPointOnBound(Vector3 pos)
	{
		return bounds.ClosestPoint(pos);
	}
}
