using Recreate.Scripts.Network.Helpers;
using UnityEngine;

namespace Recreate.Scripts.Replay;

public class NunchucksReplayHelper : MonoBehaviour
{
	public GameObject rigid0;

	public GameObject rigid1;

	public GameObject bone0;

	public GameObject bone1;

	private void Awake()
	{
		StaticGameInfo singleton = SingletonMonoBehaviour<StaticGameInfo>.singleton;
		if (singleton == null)
		{
			Debug.LogErrorFormat("Can not find StaticGameInfo in {0}", base.name);
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			AddTargetComponent(rigid0);
			AddTargetComponent(rigid1);
		}
		else
		{
			AddTargetComponent(bone0);
			AddTargetComponent(bone1);
		}
	}

	private void AddTargetComponent(GameObject obj)
	{
		obj.AddComponent<TransNetworkHelper>();
		obj.AddComponent<MotionSmoother>();
	}
}
