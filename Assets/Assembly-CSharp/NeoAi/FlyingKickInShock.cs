using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements;

namespace NeoAi;

[TaskCategory("NeoAi/ShockWave")]
public class FlyingKickInShock : FlyingKickRoot
{
	protected override float Utility()
	{
		IShockWaveScene shockWaveScene = base.curSceneContext as IShockWaveScene;
		if (shockWaveScene.IsWindBursting())
		{
			return 0f;
		}
		return base.Utility();
	}
}
