using Bolt;
using UnityEngine;

namespace Network;

public class LoadingSceneNetworkEntity : BaseNetworkEntity<ILoadingSceneState>
{
	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			BoltEntity component = GetComponent<BoltEntity>();
			ServerManager.singleton.RegisterService(component);
		}
	}

	private void Update()
	{
		if (m_IsAttached && BoltNetwork.isServer)
		{
			base.state.nextSceneName = SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName;
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("nextSceneName", OnNextSceneNameChanged);
		}
	}

	private void OnNextSceneNameChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		ILoadingSceneState loadingSceneState = (ILoadingSceneState)state;
		SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = loadingSceneState.nextSceneName;
		Debug.LogFormat("[LoadingSceneNetworkEntity] OnNextSceneNameChanged new nextSceneName:{0}", loadingSceneState.nextSceneName);
	}
}
