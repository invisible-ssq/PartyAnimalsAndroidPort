using System.Collections.Generic;

public class Node<T>
{
	public T element;

	public List<Node<T>> children;

	public Node<T> father;

	public bool isRoot;

	public Node(T ele_)
	{
		element = ele_;
		children = new List<Node<T>>();
	}

	public void AddChild(Node<T> node)
	{
		children.Add(node);
	}

	public void SetFather(Node<T> father_)
	{
		father = father_;
	}
}
