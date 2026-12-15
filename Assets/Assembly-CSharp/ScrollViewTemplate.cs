using System;
using System.Collections;
using System.Collections.Generic;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollViewTemplate : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	public enum Direction
	{
		None,
		Down,
		Up
	}

	public float bounceOffset = 100f;

	public float velocityDelta = 1f;

	public int velocityRowRadio;

	public ScrollViewDataSupplier m_ScrollViewDataSupplier;

	public HeoScrollRect m_ScrollRect;

	protected RectTransform m_Contentrect;

	public Vector2 m_ItemCellSize;

	public Vector2 m_ItemSpacing;

	public List<Vector2> spacings;

	public float m_EdgeSizeX;

	public float m_EdgeSizeY;

	public float m_PaddingInBottom;

	protected bool isInfiniteScrollView = false;

	protected int limit_count;

	protected Vector2 initContentPos;

	public int m_ItemNumPerRow = 1;

	protected int m_RedundantItemLimit = 1;

	public int m_MaxRowNum = 15;

	protected int m_ItemStartIndex = 0;

	protected int m_ItemEndIndex = 0;

	private bool scrollViewOnTheBottom = false;

	protected float m_ContentHalfHeight;

	protected Direction m_CurrentMovingDirection = Direction.None;

	public int listViewLimitCount = 15;

	public int listViewVisibleCount = 9;

	public float scrollbarOffset;

	public float contentOffset;

	public float alphaOneOffset;

	public float alphaZeroOffset;

	public Scrollbar scrollbar;

	public RectTransform Contentrect
	{
		get
		{
			if (m_Contentrect == null)
			{
				m_Contentrect = base.transform.Find("Viewport/Content").GetComponent<RectTransform>();
			}
			return m_Contentrect;
		}
		set
		{
			m_Contentrect = value;
		}
	}

	public int redundantItemLimit
	{
		get
		{
			return m_RedundantItemLimit;
		}
		set
		{
			if (m_RedundantItemLimit != value)
			{
				m_RedundantItemLimit = value;
			}
		}
	}

	public int itemStartIndex
	{
		get
		{
			return m_ItemStartIndex;
		}
		set
		{
			if (m_ItemStartIndex != value)
			{
				m_ItemStartIndex = value;
			}
		}
	}

	public int itemEndIndex
	{
		get
		{
			return m_ItemEndIndex;
		}
		set
		{
			if (m_ItemEndIndex != value)
			{
				m_ItemEndIndex = value;
			}
		}
	}

	public virtual void Awake()
	{
		scrollbarOffset = (float)listViewVisibleCount * m_ItemCellSize.y + (float)(listViewVisibleCount - 1) * m_ItemSpacing.y + 2f * m_EdgeSizeY;
		m_ScrollViewDataSupplier.scrollViewTemplate = this;
		SetScrollViewLayoutElement();
		limit_count = m_MaxRowNum * m_ItemNumPerRow;
		itemEndIndex = Mathf.Min(m_MaxRowNum * m_ItemNumPerRow - 1, m_ScrollViewDataSupplier.GetItemNum() - 1);
		float num = (float)m_ItemNumPerRow * m_ItemCellSize.x + (float)(m_ItemNumPerRow - 1) * m_ItemSpacing.x;
		float num2 = ((RectTransform)base.transform).rect.width - num;
		m_EdgeSizeX = num2 * 0.5f;
		m_ScrollRect = base.transform.GetComponent<HeoScrollRect>();
		limit_count = m_MaxRowNum * m_ItemNumPerRow;
	}

	public virtual void SetScrollViewLayoutElement()
	{
		m_MaxRowNum = listViewLimitCount;
		m_ItemNumPerRow = 1;
		limit_count = m_MaxRowNum * m_ItemNumPerRow;
		itemEndIndex = Mathf.Min(m_MaxRowNum * m_ItemNumPerRow - 1, m_ScrollViewDataSupplier.GetItemNum() - 1);
		float num = (float)m_ItemNumPerRow * m_ItemCellSize.x + (float)(m_ItemNumPerRow - 1) * m_ItemSpacing.x;
		float num2 = ((RectTransform)base.transform).rect.width - num;
		m_EdgeSizeX = num2 * 0.5f;
	}

	public virtual void OnItemUpdated(int index)
	{
		if (base.gameObject.activeSelf)
		{
			GameObject childGoByIndex = GetChildGoByIndex(index);
			if (childGoByIndex != null)
			{
				m_ScrollViewDataSupplier.FillDataToItem(childGoByIndex, index, newAdded: false);
			}
		}
	}

	public virtual void OnItemAdded(int index)
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (isInfiniteScrollView)
		{
			if (Contentrect.childCount < limit_count)
			{
				GameObject go = InstantiateItem(index);
				m_ScrollViewDataSupplier.FillDataToItem(go, index, newAdded: true);
				itemStartIndex = 0;
				itemEndIndex = Contentrect.childCount - 1;
			}
			else if (itemStartIndex != 0 && itemEndIndex == m_ScrollViewDataSupplier.GetItemNum() - 2)
			{
				if (index <= itemEndIndex - listViewVisibleCount + 1)
				{
					itemStartIndex++;
					itemEndIndex++;
					if (itemEndIndex % m_ItemNumPerRow == 0)
					{
						Vector2 anchoredPosition = Contentrect.anchoredPosition;
						anchoredPosition = new Vector2(anchoredPosition.x, anchoredPosition.y + (m_ItemCellSize.y + m_ItemSpacing.y));
						Contentrect.anchoredPosition = anchoredPosition;
						m_RedundantItemLimit++;
					}
					if (index >= itemStartIndex)
					{
						Transform child = Contentrect.GetChild(0);
						child.SetSiblingIndex(index - itemStartIndex);
						m_ScrollViewDataSupplier.FillDataToItem(child.gameObject, index, newAdded: true);
					}
				}
				else if (index < itemEndIndex)
				{
					Transform child2 = Contentrect.GetChild(Contentrect.childCount - 1);
					child2.SetSiblingIndex(index - itemStartIndex);
					m_ScrollViewDataSupplier.FillDataToItem(child2.gameObject, index, newAdded: true);
				}
			}
			else if (index <= itemEndIndex)
			{
				if (index <= itemStartIndex)
				{
					itemStartIndex++;
					itemEndIndex++;
					if (itemEndIndex % m_ItemNumPerRow == 0)
					{
						Vector2 anchoredPosition2 = Contentrect.anchoredPosition;
						anchoredPosition2 = new Vector2(anchoredPosition2.x, anchoredPosition2.y + (m_ItemCellSize.y + m_ItemSpacing.y));
						Contentrect.anchoredPosition = anchoredPosition2;
						m_RedundantItemLimit++;
					}
				}
				else
				{
					Transform child3 = Contentrect.GetChild(Contentrect.childCount - 1);
					child3.SetSiblingIndex(index - itemStartIndex);
					m_ScrollViewDataSupplier.FillDataToItem(child3.gameObject, index, newAdded: true);
				}
			}
		}
		else
		{
			GameObject go2 = InstantiateItem(index);
			m_ScrollViewDataSupplier.FillDataToItem(go2, index, newAdded: true);
		}
		UpdateInternalItem(m_ScrollViewDataSupplier.GetItemNum());
		for (int i = 0; i < Contentrect.childCount; i++)
		{
			Transform child4 = Contentrect.GetChild(i);
			PositionContentChild(child4 as RectTransform, itemStartIndex + i);
		}
		UpdateRoomItemAlpha();
	}

	public virtual void OnItemDeleted(int itemNum)
	{
		UpdateInternalItem(itemNum);
	}

	public virtual void OnItemCleared()
	{
		itemStartIndex = 0;
		itemEndIndex = 0;
		Reset();
	}

	public virtual IEnumerator OnListRefreshed()
	{
		SetScrollViewLayoutElement();
		int itemNum = m_ScrollViewDataSupplier.GetItemNum();
		if (isInfiniteScrollView)
		{
			OnItemCleared();
			itemNum = Mathf.Min(itemNum, limit_count);
			itemStartIndex = 0;
			itemEndIndex = itemNum - 1;
			m_RedundantItemLimit = 1;
			float halfContentHeight = Contentrect.rect.height * 0.5f;
			Contentrect.anchoredPosition = new Vector2(Contentrect.anchoredPosition.x, -1f * halfContentHeight);
		}
		else
		{
			OnItemCleared();
		}
		yield return new WaitUntil(() => Contentrect.childCount == 0);
		UpdateInternalItem(m_ScrollViewDataSupplier.GetItemNum());
		while (Contentrect.childCount < itemNum)
		{
			InstantiateItem(0);
		}
		int childIndex = 0;
		while (childIndex < Contentrect.childCount)
		{
			Transform childTransform = Contentrect.GetChild(childIndex);
			m_ScrollViewDataSupplier.FillDataToItem(childTransform.gameObject, childIndex, newAdded: true);
			PositionContentChild(childTransform as RectTransform, childIndex);
			int num = childIndex + 1;
			childIndex = num;
		}
	}

	protected void MoveRedundantGos()
	{
		m_CurrentMovingDirection = GetMovingDirection();
		scrollViewOnTheBottom = false;
		if (Contentrect.transform.childCount != 0)
		{
			if (Contentrect.anchoredPosition.y == Contentrect.rect.height / -2f)
			{
				m_RedundantItemLimit = 1;
			}
			MoveRedundantGos(m_CurrentMovingDirection);
		}
	}

	public void OnNavigationMove(MoveDirection moveDirection)
	{
		switch (moveDirection)
		{
		case MoveDirection.Up:
			MoveRedundantGos(Direction.Up, cancelHover: false);
			break;
		case MoveDirection.Down:
			MoveRedundantGos(Direction.Down, cancelHover: false);
			break;
		}
	}

	public void OnScrollbarDragging(float value)
	{
		Rect rect = Contentrect.rect;
		float y = value * (rect.height - scrollbarOffset) - rect.height / 2f + contentOffset;
		Contentrect.anchoredPosition = new Vector2(Contentrect.anchoredPosition.x, y);
	}

	private void MoveRedundantGos(Direction moveDirection, bool cancelHover = true)
	{
		if (Contentrect.childCount == 0)
		{
			return;
		}
		switch (moveDirection)
		{
		case Direction.Down:
		{
			if (itemEndIndex == m_ScrollViewDataSupplier.GetItemNum() - 1 && !scrollViewOnTheBottom)
			{
				scrollViewOnTheBottom = true;
			}
			RectTransform rectTransform = Contentrect.GetChild(0) as RectTransform;
			float num = Contentrect.anchoredPosition.y - Contentrect.rect.height / -2f - (m_ItemCellSize.y + m_ItemSpacing.y) * (float)m_RedundantItemLimit;
			if (!(num > 0f))
			{
				break;
			}
			int num2 = Mathf.CeilToInt(num / (m_ItemCellSize.y + m_ItemSpacing.y * 0.5f));
			for (int i = 0; i < num2; i++)
			{
				if (itemEndIndex >= m_ScrollViewDataSupplier.GetItemNum() - 1)
				{
					continue;
				}
				for (int j = 0; j < m_ItemNumPerRow; j++)
				{
					if (itemEndIndex < m_ScrollViewDataSupplier.GetItemNum() - 1)
					{
						rectTransform = Contentrect.GetChild(0) as RectTransform;
						itemEndIndex++;
						itemStartIndex++;
						rectTransform.anchoredPosition = GetItemPos(itemEndIndex);
						rectTransform.SetAsLastSibling();
						m_ScrollViewDataSupplier.FillDataToItem(rectTransform.gameObject, itemEndIndex, newAdded: true);
					}
				}
				m_RedundantItemLimit++;
			}
			break;
		}
		case Direction.Up:
		{
			RectTransform rectTransform2 = Contentrect.GetChild(Contentrect.childCount - 1) as RectTransform;
			float num3 = (m_ItemCellSize.y + m_ItemSpacing.y) * (float)(m_RedundantItemLimit - 1) - (Contentrect.anchoredPosition.y - Contentrect.rect.height / -2f);
			if (!(num3 > 0f))
			{
				break;
			}
			int num4 = Mathf.CeilToInt(num3 / (m_ItemCellSize.y + m_ItemSpacing.y * 0.5f));
			for (int k = 0; k < num4; k++)
			{
				if (itemStartIndex <= 0)
				{
					continue;
				}
				for (int l = 0; l < m_ItemNumPerRow; l++)
				{
					if (itemStartIndex > 0)
					{
						itemEndIndex--;
						itemStartIndex--;
						rectTransform2 = Contentrect.GetChild(Contentrect.childCount - 1) as RectTransform;
						m_ScrollViewDataSupplier.FillDataToItem(rectTransform2.gameObject, itemStartIndex, newAdded: true);
						rectTransform2.anchoredPosition = GetItemPos(itemStartIndex);
						rectTransform2.SetAsFirstSibling();
					}
				}
				m_RedundantItemLimit--;
			}
			break;
		}
		default:
			if (scrollViewOnTheBottom)
			{
				scrollViewOnTheBottom = false;
			}
			break;
		}
		if (moveDirection != 0)
		{
			UpdateRoomItemAlpha(cancelHover);
		}
	}

	public void UpdateUnvisibleRoomItemAlpha()
	{
		for (int i = 0; i < Mathf.Min(listViewVisibleCount, Contentrect.childCount); i++)
		{
			RectTransform rectTransform = Contentrect.GetChild(i).transform as RectTransform;
			RoomItemScript component = rectTransform.GetComponent<RoomItemScript>();
			component.needFade = true;
			component.roomItem3DAnimation.Disable(disabled: false);
			component.roomItem3DAnimation.NarrowHoverMeshInstant();
		}
		if (Contentrect.childCount > listViewVisibleCount)
		{
			for (int j = listViewVisibleCount; j < Contentrect.childCount; j++)
			{
				RectTransform rectTransform2 = Contentrect.GetChild(j).transform as RectTransform;
				RoomItemScript component2 = rectTransform2.GetComponent<RoomItemScript>();
				component2.needFade = false;
				component2.roomItem3DAnimation.Disable(disabled: true);
				component2.roomItem3DAnimation.NarrowHoverMeshInstant();
			}
		}
	}

	public void UpdateRoomItemAlpha(bool cancelHover = true)
	{
		int num = 0;
		float num2 = 100f;
		int num3 = -1;
		bool flag = false;
		for (num = 0; num < Contentrect.childCount; num++)
		{
			RectTransform rectTransform = Contentrect.GetChild(num).transform as RectTransform;
			float num4 = alphaZeroOffset - rectTransform.transform.position.y;
			float num5 = num4 / alphaOneOffset;
			if (num5 >= 0f && num5 <= 1f)
			{
				RoomItemScript component = rectTransform.GetComponent<RoomItemScript>();
				if (component != null)
				{
					component.SetDisplayItemsAlpha(num5, num5);
				}
				if (Contentrect.childCount > num + listViewVisibleCount)
				{
					RectTransform rectTransform2 = Contentrect.GetChild(num + listViewVisibleCount).transform as RectTransform;
					component = rectTransform2.GetComponent<RoomItemScript>();
					if (component != null)
					{
						component.SetDisplayItemsAlpha(1f - num5, 1f - num5);
					}
				}
				flag = true;
				break;
			}
			if (num5 > 1f && num5 < num2)
			{
				num2 = num5;
				num3 = num;
			}
		}
		if (!flag)
		{
			if (num3 == -1)
			{
				return;
			}
			int num6 = num3;
			for (int i = 0; i < num6; i++)
			{
				RectTransform rectTransform3 = Contentrect.GetChild(i).transform as RectTransform;
				RoomItemScript component = rectTransform3.GetComponent<RoomItemScript>();
				if (component != null)
				{
					component.SetDisplayItemsAlpha(0f);
					component.roomItem3DAnimation.Disable(disabled: true);
					if (cancelHover)
					{
						component.roomItem3DAnimation.NarrowHoverMeshInstant();
					}
				}
			}
			for (int j = num6; j < Mathf.Min(num6 + listViewVisibleCount, Contentrect.childCount); j++)
			{
				RectTransform rectTransform4 = Contentrect.GetChild(j).transform as RectTransform;
				RoomItemScript component = rectTransform4.GetComponent<RoomItemScript>();
				if (component != null)
				{
					component.SetDisplayItemsAlpha(1f, 1f);
					component.roomItem3DAnimation.Disable(disabled: false);
					if (cancelHover)
					{
						component.roomItem3DAnimation.NarrowHoverMeshInstant();
					}
				}
			}
			for (int k = num6 + listViewVisibleCount; k < Contentrect.childCount; k++)
			{
				RectTransform rectTransform5 = Contentrect.GetChild(k).transform as RectTransform;
				RoomItemScript component = rectTransform5.GetComponent<RoomItemScript>();
				if (component != null)
				{
					component.SetDisplayItemsAlpha(0f);
					component.roomItem3DAnimation.Disable(disabled: true);
					if (cancelHover)
					{
						component.roomItem3DAnimation.NarrowHoverMeshInstant();
					}
				}
			}
			return;
		}
		int num7 = 1;
		if (num >= 0)
		{
			Transform child = Contentrect.GetChild(num);
			RoomItemScript component = child.GetComponent<RoomItemScript>();
			if (component != null && component.GetRoomItemAlpha() < 0.1f)
			{
				num++;
				num7 = 0;
			}
		}
		for (int l = 0; l < num - 1; l++)
		{
			RectTransform rectTransform6 = Contentrect.GetChild(l).transform as RectTransform;
			RoomItemScript component = rectTransform6.GetComponent<RoomItemScript>();
			if (component != null)
			{
				component.SetDisplayItemsAlpha(0f);
				component.roomItem3DAnimation.Disable(disabled: true);
				if (cancelHover)
				{
					component.roomItem3DAnimation.NarrowHoverMeshInstant();
				}
			}
		}
		for (int m = num + num7; m < Mathf.Min(num + listViewVisibleCount, Contentrect.childCount); m++)
		{
			RectTransform rectTransform7 = Contentrect.GetChild(m).transform as RectTransform;
			RoomItemScript component = rectTransform7.GetComponent<RoomItemScript>();
			if (component != null)
			{
				component.SetDisplayItemsAlpha(1f, 1f);
				component.roomItem3DAnimation.Disable(disabled: false);
				if (cancelHover)
				{
					component.roomItem3DAnimation.NarrowHoverMeshInstant();
				}
			}
		}
		for (int n = num + listViewVisibleCount + num7; n < Contentrect.childCount; n++)
		{
			RectTransform rectTransform8 = Contentrect.GetChild(n).transform as RectTransform;
			RoomItemScript component = rectTransform8.GetComponent<RoomItemScript>();
			if (component != null)
			{
				component.SetDisplayItemsAlpha(0f);
				component.roomItem3DAnimation.Disable(disabled: true);
				if (cancelHover)
				{
					component.roomItem3DAnimation.NarrowHoverMeshInstant();
				}
			}
		}
	}

	public virtual Vector2 GetItemPos(int index)
	{
		int num = index % m_ItemNumPerRow;
		float num2 = (float)num * (m_ItemCellSize.x + m_ItemSpacing.x) + m_ItemCellSize.x * 0.5f;
		int num3 = index / m_ItemNumPerRow;
		float y = -1f * ((float)num3 * (m_ItemCellSize.y + m_ItemSpacing.y) + m_ItemCellSize.y * 0.5f + m_EdgeSizeY);
		return new Vector2(num2 + m_EdgeSizeX, y);
	}

	protected virtual void UpdateContentRectSize(int itemNum)
	{
		int num = (itemNum - 1) / m_ItemNumPerRow + 1;
		float a = (float)num * m_ItemCellSize.y + (float)(num - 1) * m_ItemSpacing.y + m_PaddingInBottom + m_EdgeSizeY;
		float height = (base.transform as RectTransform).rect.height;
		a = Mathf.Max(a, height) + m_EdgeSizeY;
		float y = Contentrect.sizeDelta.y;
		Contentrect.sizeDelta = new Vector2(Contentrect.sizeDelta.x, a);
		m_ContentHalfHeight = Contentrect.sizeDelta.y * 0.5f;
		Vector2 anchoredPosition = Contentrect.anchoredPosition;
		if (itemNum > 0)
		{
			if (a - y < 0f && anchoredPosition.y + height == y / 2f)
			{
				anchoredPosition.y += (a - y) * 0.5f;
			}
			else
			{
				anchoredPosition.y -= (a - y) * 0.5f;
			}
		}
		else
		{
			anchoredPosition.y = -1f * m_ContentHalfHeight;
		}
		if (anchoredPosition.y < m_ContentHalfHeight * -1f)
		{
			anchoredPosition.y = -1f * m_ContentHalfHeight;
		}
		else if (anchoredPosition.y > m_ContentHalfHeight - height)
		{
			anchoredPosition.y = m_ContentHalfHeight - height;
		}
		Contentrect.anchoredPosition = anchoredPosition;
	}

	public void UpdateInternalItem(int itemNum)
	{
		UpdateContentRectSize(itemNum);
	}

	private GameObject GetItemGoByIndex(int index)
	{
		if (index < Contentrect.childCount)
		{
			return Contentrect.GetChild(index).gameObject;
		}
		return InstantiateItem(index);
	}

	private GameObject InstantiateItem(int index)
	{
		if (m_ScrollViewDataSupplier == null || Contentrect == null)
		{
			return null;
		}
		GameObject gameObject = m_ScrollViewDataSupplier.InstantiateItem();
		if (gameObject.transform.parent != Contentrect.transform)
		{
			gameObject.transform.SetParent(Contentrect.transform, worldPositionStays: false);
			gameObject.transform.SetSiblingIndex(index);
		}
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.localPosition = Vector3.zero;
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one;
		component.sizeDelta = m_ItemCellSize;
		RoomItemScript component2 = gameObject.GetComponent<RoomItemScript>();
		component2.FadeIn();
		return gameObject;
	}

	private void Reset()
	{
		for (int i = 0; i < Contentrect.transform.childCount; i++)
		{
			Transform childTrans = Contentrect.transform.GetChild(i);
			m_ScrollViewDataSupplier.RecycleGo(childTrans.gameObject);
			RoomItemScript component = childTrans.GetComponent<RoomItemScript>();
			component.needFade = true;
			component.FadeOut(delegate
			{
				childTrans.SetParent(null, worldPositionStays: false);
				childTrans.localScale = Vector3.one;
			});
		}
	}

	public GameObject GetChildGoByIndex(int index)
	{
		if (isInfiniteScrollView)
		{
			if (index >= itemStartIndex && index <= itemEndIndex)
			{
				return Contentrect.transform.GetChild(index - itemStartIndex).gameObject;
			}
		}
		else if (index >= 0 && index <= Contentrect.transform.childCount - 1)
		{
			try
			{
				return Contentrect.transform.GetChild(index).gameObject;
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("ScrollViewTemplate GetChildGoByIndex, ex.Message: {0}, index: {1}, child count: {2}", ex.Message, index, Contentrect.transform.childCount);
			}
		}
		return null;
	}

	public void PositionContentChild(RectTransform trans, int index)
	{
		trans.anchoredPosition = GetItemPos(index);
	}

	public Direction GetMovingDirection()
	{
		if (m_ScrollRect.velocity.y > 0f || m_ScrollRect.heoScrollVelocityY > 0f)
		{
			return Direction.Down;
		}
		if (m_ScrollRect.velocity.y < 0f || m_ScrollRect.heoScrollVelocityY < 0f)
		{
			return Direction.Up;
		}
		return Direction.None;
	}

	public void StopMovingScrollView()
	{
		m_ScrollRect.velocity = new Vector2(0f, 0f);
	}

	public void OnScroll(PointerEventData eventData)
	{
		if (eventData.scrollDelta.y > 0f)
		{
			MoveRedundantGos(Direction.Up);
		}
		else if (eventData.scrollDelta.y < 0f)
		{
			MoveRedundantGos(Direction.Down);
		}
	}

	public int GetCurrentRowIndex()
	{
		return (int)GetCurrentRowIndexFloat();
	}

	public float GetCurrentRowIndexFloat()
	{
		return (Contentrect.anchoredPosition.y - Contentrect.rect.height / -2f) / (m_ItemCellSize.y + m_ItemSpacing.y);
	}

	public float GetFirstItemAlpha()
	{
		RectTransform rectTransform = Contentrect.GetChild(0) as RectTransform;
		RoomItemScript component = rectTransform.GetComponent<RoomItemScript>();
		return component.GetRoomItemAlpha();
	}

	public bool IsScrollViewOnTheTop()
	{
		return GetCurrentRowIndex() == 0;
	}

	public void PageDown()
	{
		StopMovingScrollView();
		Vector2 anchoredPosition = Contentrect.anchoredPosition;
		float currentRowIndexFloat = GetCurrentRowIndexFloat();
		float num = (float)m_ScrollViewDataSupplier.GetItemNum() - currentRowIndexFloat - (float)listViewVisibleCount;
		if (num >= (float)listViewVisibleCount)
		{
			anchoredPosition.y += (m_ItemCellSize.y + m_ItemSpacing.y) * (float)listViewVisibleCount;
		}
		else if (num > 0f)
		{
			anchoredPosition.y += (m_ItemCellSize.y + m_ItemSpacing.y) * num;
		}
		Contentrect.anchoredPosition = anchoredPosition;
		OnNavigationMove(MoveDirection.Down);
	}

	public void PageUp()
	{
		StopMovingScrollView();
		Vector2 anchoredPosition = Contentrect.anchoredPosition;
		float currentRowIndexFloat = GetCurrentRowIndexFloat();
		if (currentRowIndexFloat >= (float)listViewVisibleCount)
		{
			anchoredPosition.y -= (m_ItemCellSize.y + m_ItemSpacing.y) * (float)listViewVisibleCount;
		}
		else if (currentRowIndexFloat > 0f)
		{
			anchoredPosition.y -= (m_ItemCellSize.y + m_ItemSpacing.y) * currentRowIndexFloat;
		}
		Contentrect.anchoredPosition = anchoredPosition;
		OnNavigationMove(MoveDirection.Up);
	}

	public bool IsLastPage()
	{
		return Mathf.Abs(GetCurrentRowIndexFloat() + (float)listViewVisibleCount - (float)m_ScrollViewDataSupplier.GetItemNum()) < 0.3f;
	}

	public bool IsFirstPage()
	{
		return Mathf.Abs(GetCurrentRowIndexFloat()) < 0.3f;
	}
}
