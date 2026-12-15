using System;
using System.Linq;
using UnityEngine;

public struct RoomSeatsState
{
	private int m_ClosedSeatsMask;

	public bool this[int index]
	{
		get
		{
			return GetClosedState(index);
		}
		set
		{
			SetClosedState(index, value);
		}
	}

	public short GetClosedSeatsMask()
	{
		int value = m_ClosedSeatsMask & 0xFFF;
		return Convert.ToInt16(value);
	}

	public RoomSeatsState(int closedSeatsMask)
	{
		m_ClosedSeatsMask = closedSeatsMask;
	}

	public void ResetSeats()
	{
		Debug.LogFormat("[RoomSeatsState] ResetSeats");
		m_ClosedSeatsMask = 0;
	}

	public bool GetClosedState(int index)
	{
		return (m_ClosedSeatsMask & (1 << index)) != 0;
	}

	public RoomSeatsState SetClosedState(int index, bool isClosed)
	{
		Debug.LogFormat("[RoomSeatsState] SetClosedState, index:{0}, isClosed:{1}", index, isClosed);
		if (isClosed)
		{
			m_ClosedSeatsMask |= 1 << index;
		}
		else
		{
			m_ClosedSeatsMask &= ~(1 << index);
		}
		return this;
	}

	public int GetMaxGamerNum()
	{
		return GetMaxGamerNum(m_ClosedSeatsMask);
	}

	public int GetMaxCharacterNum()
	{
		return GetMaxCharacterNum(m_ClosedSeatsMask);
	}

	public int GetMaxCharacterNumInColumn(int columnStartIndex)
	{
		return GetOpenSeatsNumInColumn(columnStartIndex, m_ClosedSeatsMask);
	}

	public int GetMaxObserverNum()
	{
		return GetMaxObserverNum(m_ClosedSeatsMask);
	}

	public static bool operator ==(RoomSeatsState lhs, RoomSeatsState rhs)
	{
		return lhs.m_ClosedSeatsMask == rhs.m_ClosedSeatsMask;
	}

	public static bool operator !=(RoomSeatsState lhs, RoomSeatsState rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RoomSeatsState roomSeatsState))
		{
			return false;
		}
		return m_ClosedSeatsMask == roomSeatsState.m_ClosedSeatsMask;
	}

	public override int GetHashCode()
	{
		return m_ClosedSeatsMask;
	}

	public override string ToString()
	{
		return Convert.ToString(m_ClosedSeatsMask, 2).PadLeft(12, '0');
	}

	public static int GetMaxGamerNum(int closedSeatsMask)
	{
		return GetOpenSeatsNum(0, 12, closedSeatsMask);
	}

	public static int GetMaxCharacterNum(int closedSeatsMask)
	{
		return GetOpenSeatsNum(0, 8, closedSeatsMask);
	}

	public static int GetMaxCharacterNumInTeam1(int closedSeatsMask)
	{
		return GetOpenSeatsNumInColumn(1, closedSeatsMask);
	}

	public static int GetMaxCharacterNumInTeam2(int closedSeatsMask)
	{
		return GetOpenSeatsNumInColumn(2, closedSeatsMask);
	}

	public static int GetMaxObserverNum(int closedSeatsMask)
	{
		return GetOpenSeatsNum(8, 12, closedSeatsMask);
	}

	private static int GetOpenSeatsNum(int from, int to, int mask)
	{
		int num = 0;
		for (int i = from; i < to; i++)
		{
			if (((1 << i) & mask) == 0)
			{
				num++;
			}
		}
		return num;
	}

	private static int GetOpenSeatsNumInColumn(int columnStartIndex, int mask)
	{
		int num = 0;
		switch (columnStartIndex)
		{
		case 1:
			num += GlobalVariables.kTeam1RoomIndexArray.Select((int t) => t - 1).Count((int index) => ((1 << index) & mask) == 0);
			break;
		case 2:
			num += GlobalVariables.kTeam2RoomIndexArray.Select((int t) => t - 1).Count((int index) => ((1 << index) & mask) == 0);
			break;
		case 9:
			num += GlobalVariables.kSpectatorRoomIndexArray.Select((int t) => t - 1).Count((int index) => ((1 << index) & mask) == 0);
			break;
		}
		return num;
	}
}
