using System.Collections.Generic;
using Recreate.Scripts.Core.Managers;
using Replay;
using UnityEngine;

public class JointManager : MonoBehaviour
{
	public List<Node<CustomJoint>> joints;

	public List<CustomJoint> visitList;

	private bool requireUpdate;

	public void Awake()
	{
		joints = new List<Node<CustomJoint>>();
		visitList = new List<CustomJoint>();
		requireUpdate = true;
	}

	public void RequireUpdate()
	{
		requireUpdate = true;
	}

	public void Insert(Node<CustomJoint> jointNode)
	{
		joints.Add(jointNode);
		requireUpdate = true;
	}

	public void Remove(Node<CustomJoint> jointNode)
	{
		joints.Remove(jointNode);
		requireUpdate = true;
	}

	public void BuildVisitList()
	{
		visitList.Clear();
		Stack<Node<CustomJoint>> stack = new Stack<Node<CustomJoint>>();
		foreach (Node<CustomJoint> joint in joints)
		{
			stack.Push(joint);
			while (stack.Count > 0)
			{
				Node<CustomJoint> node = stack.Pop();
				visitList.Add(node.element);
				if (node.children.Count > 0)
				{
					for (int num = node.children.Count - 1; num >= 0; num--)
					{
						stack.Push(node.children[num]);
					}
				}
			}
		}
	}

	public void Traverse()
	{
		float num = ((SingletonMonoBehaviour<ReplayManager>.singleton == null || SingletonMonoBehaviour<HeoSlowMotionManager>.singleton == null) ? 1f : (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying ? Mathf.Abs(SingletonMonoBehaviour<ReplayManager>.singleton.replaySpeed) : ((!SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion) ? 1f : SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed)));
		float dt = Time.deltaTime * num;
		foreach (CustomJoint visit in visitList)
		{
			visit.CustomUpdateFunc(dt);
		}
	}

	private void Update()
	{
		if (requireUpdate)
		{
			BuildVisitList();
			requireUpdate = false;
		}
		Traverse();
	}
}
