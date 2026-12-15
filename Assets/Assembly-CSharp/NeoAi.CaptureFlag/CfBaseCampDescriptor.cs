using System;
using System.Collections.Generic;

namespace NeoAi.CaptureFlag;

public class CfBaseCampDescriptor : iDescriptor, IComparable<CfBaseCampDescriptor>
{
	private Zone m_Zone;

	private List<TreasureDescriptor> m_KeepTreasures = new List<TreasureDescriptor>();

	public List<TreasureDescriptor> KeepTreasures
	{
		get
		{
			return m_KeepTreasures;
		}
		set
		{
			m_KeepTreasures = value;
		}
	}

	public int CompareTo(CfBaseCampDescriptor other)
	{
		return (m_Zone != other.m_Zone) ? (-1) : 0;
	}
}
