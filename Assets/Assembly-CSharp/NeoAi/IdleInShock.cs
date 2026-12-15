using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;

namespace NeoAi;

[TaskCategory("NeoAi/ShockWave")]
public class IdleInShock : NeoAi.BehaviorTree.Movements.UntilityMove.Idle
{
	public IdleInShock()
	{
		m_FlockFunc = (IPlayerContext a, IPlayerContext b) => false;
	}
}
