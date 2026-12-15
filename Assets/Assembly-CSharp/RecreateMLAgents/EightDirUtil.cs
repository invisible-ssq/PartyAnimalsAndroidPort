using UnityEngine;

namespace RecreateMLAgents;

public class EightDirUtil
{
	private class QuadrantData
	{
		public int[] eightDirIdx;
	}

	private readonly Vector2[] eightDir = new Vector2[8]
	{
		new Vector2(1f, 0f),
		new Vector2(1f, 1f),
		new Vector2(0f, 1f),
		new Vector2(-1f, 1f),
		new Vector2(-1f, 0f),
		new Vector2(-1f, -1f),
		new Vector2(0f, -1f),
		new Vector2(1f, -1f)
	};

	private readonly QuadrantData[] fourQuadrant = new QuadrantData[4]
	{
		new QuadrantData
		{
			eightDirIdx = new int[3] { 0, 1, 2 }
		},
		new QuadrantData
		{
			eightDirIdx = new int[3] { 2, 3, 4 }
		},
		new QuadrantData
		{
			eightDirIdx = new int[3] { 4, 5, 6 }
		},
		new QuadrantData
		{
			eightDirIdx = new int[3] { 6, 7, 0 }
		}
	};

	public Vector2 GetClosestDir(Vector2 input)
	{
		if (input.x > 0f && input.y > 0f)
		{
			return GetEightDirInQuadrant(0, input);
		}
		if (input.x < 0f && input.y > 0f)
		{
			return GetEightDirInQuadrant(1, input);
		}
		if (input.x < 0f && input.y < 0f)
		{
			return GetEightDirInQuadrant(2, input);
		}
		return GetEightDirInQuadrant(3, input);
	}

	private Vector2 GetEightDirInQuadrant(int quadrantId, Vector2 input)
	{
		for (int i = 0; i < 3; i++)
		{
			if (Vector2.Angle(input, eightDir[fourQuadrant[quadrantId].eightDirIdx[i]]) <= 22.5f)
			{
				return eightDir[fourQuadrant[quadrantId].eightDirIdx[i]];
			}
		}
		return Vector2.zero;
	}
}
