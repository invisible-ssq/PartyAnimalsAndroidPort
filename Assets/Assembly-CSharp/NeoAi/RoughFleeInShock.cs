using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;

namespace NeoAi;

[TaskCategory("NeoAi/ShockWave")]
public class RoughFleeInShock : RoughDeadFlee
{
	public RoughFleeInShock()
	{
		m_FlockFunc = (IPlayerContext a, IPlayerContext b) => false;
	}
}
