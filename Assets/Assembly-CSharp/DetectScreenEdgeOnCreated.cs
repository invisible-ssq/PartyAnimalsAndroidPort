using UnityEngine;
using UnityEngine.UI;

public class DetectScreenEdgeOnCreated : MonoBehaviour
{
	private enum Direction
	{
		Up,
		Down,
		Left,
		Right
	}

	public float upPadding;

	public float downPadding;

	public float leftPadding;

	public float rightPadding;

	private RectTransform m_RectTransform;

	private void Awake()
	{
		m_RectTransform = GetComponent<RectTransform>();
		if (m_RectTransform == null)
		{
			Object.Destroy(this);
		}
	}

	private void Start()
	{
		if (!(m_RectTransform.rect.width > (float)Screen.width) && !(m_RectTransform.rect.height > (float)Screen.height))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_RectTransform);
			if (FindLargestValueAt(Direction.Up) > (float)Screen.height - upPadding)
			{
				MoveTo(Direction.Down);
			}
			if (FindLargestValueAt(Direction.Down) < downPadding)
			{
				MoveTo(Direction.Up);
			}
			if (FindLargestValueAt(Direction.Left) < leftPadding)
			{
				MoveTo(Direction.Right);
			}
			if (FindLargestValueAt(Direction.Right) > (float)Screen.width - rightPadding)
			{
				MoveTo(Direction.Left);
			}
		}
	}

	private void MoveTo(Direction dir)
	{
		switch (dir)
		{
		case Direction.Up:
			base.transform.position += new Vector3(0f, m_RectTransform.rect.height * m_RectTransform.lossyScale.y, 0f);
			break;
		case Direction.Down:
			base.transform.position -= new Vector3(0f, m_RectTransform.rect.height * m_RectTransform.lossyScale.y, 0f);
			break;
		case Direction.Left:
			base.transform.position -= new Vector3(m_RectTransform.rect.width * m_RectTransform.lossyScale.x, 0f, 0f);
			break;
		case Direction.Right:
			base.transform.position += new Vector3(m_RectTransform.rect.width * m_RectTransform.lossyScale.x, 0f, 0f);
			break;
		}
	}

	private float FindLargestValueAt(Direction dir)
	{
		return dir switch
		{
			Direction.Up => base.transform.position.y + m_RectTransform.rect.max.y * m_RectTransform.lossyScale.y, 
			Direction.Down => base.transform.position.y + m_RectTransform.rect.min.y * m_RectTransform.lossyScale.y, 
			Direction.Left => base.transform.position.x + m_RectTransform.rect.min.x * m_RectTransform.lossyScale.x, 
			Direction.Right => base.transform.position.x + m_RectTransform.rect.max.x * m_RectTransform.lossyScale.x, 
			_ => 0f, 
		};
	}
}
