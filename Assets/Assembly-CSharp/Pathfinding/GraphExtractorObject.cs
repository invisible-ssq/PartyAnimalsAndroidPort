using UnityEngine;

namespace Pathfinding;

public class GraphExtractorObject : GraphUpdateObject
{
	public GraphExtractorObject(Bounds b)
		: base(b)
	{
	}

	public override void Apply(GraphNode node)
	{
		base.Apply(node);
	}
}
