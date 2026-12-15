using DG.Tweening;
using UnityEngine;

namespace Suyi;

public class IlluminationNode : MonoBehaviour
{
	private int m_State;

	public bool IsControllableByManager => m_State == 0;

	public void SetState(int newState)
	{
		m_State = newState;
		if (newState == 1)
		{
			GetComponent<Renderer>().material.DOFloat(0f, "_CutoutOpacity", 0f);
		}
	}
}
