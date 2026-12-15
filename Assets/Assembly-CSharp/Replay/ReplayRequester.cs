using Character;
using UnityEngine;

namespace Replay;

public class ReplayRequester : SingletonMonoBehaviour<ReplayRequester>, ReplayManager.IVideoPlayCallbacks
{
	public struct RequestOrCancelReplayResult
	{
		public bool isRequest;

		public bool isSuccess;
	}

	private bool m_IsKeyboardRequest = true;

	private ControllerButton m_LocalReplayButton = new ControllerButton("LocalReplay");

	private bool m_IsReplayVideoPlaying = false;

	public bool isKeyboardRequest
	{
		get
		{
			return m_IsKeyboardRequest;
		}
		set
		{
			if (m_IsKeyboardRequest != value)
			{
				m_IsKeyboardRequest = value;
				Debug.LogFormat("new isKeyboardRequest:{0}", m_IsKeyboardRequest);
			}
		}
	}

	public MainController requesterMainController { get; set; }

	private void Start()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddVideoPlayCallbacks(this);
		}
	}

	private new void OnDestroy()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveVideoPlayCallback(this);
		}
	}

	private void Update()
	{
		if (!HelperUtil.IsRedPillExist())
		{
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				SingletonMonoBehaviour<ReplayManager>.singleton.CancelReplay();
			}
		}
		else
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.Ongoing || !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
			{
				return;
			}
			if (KMInput.GetKeyDown(KeyCode.Y))
			{
				bool flag = false;
				MainController mainController = null;
				if (!m_IsReplayVideoPlaying)
				{
					if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
					{
						if (SingletonMonoBehaviour<BaseGameController>.singleton.gameTimePassed >= (float)GlobalVariables.kReplayTime)
						{
							flag = true;
						}
					}
					else
					{
						MainController mainController2 = null;
						for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; i++)
						{
							MainController mainController3 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
							if (mainController3.gamerInfo.isFirstPlayer)
							{
								mainController2 = mainController3;
								break;
							}
						}
						if (Time.realtimeSinceStartup - mainController2.replayEnabledTime > 0f)
						{
							flag = true;
							mainController = mainController2;
						}
					}
				}
				if (flag)
				{
					RequestOrCancelReplayResult requestOrCancelReplayResult = RequestOrCancelReplay(mainController);
					if (requestOrCancelReplayResult.isSuccess && requestOrCancelReplayResult.isRequest)
					{
						isKeyboardRequest = true;
					}
				}
			}
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
			{
				if (SingletonMonoBehaviour<GamepadManager>.singleton.GetDefaultButton(75) && SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_LocalReplayButton) && SingletonMonoBehaviour<BaseGameController>.singleton.gameTimePassed >= (float)GlobalVariables.kReplayTime)
				{
					RequestOrCancelReplayResult requestOrCancelReplayResult2 = RequestOrCancelReplay(null);
					if (requestOrCancelReplayResult2.isSuccess && requestOrCancelReplayResult2.isRequest)
					{
						isKeyboardRequest = false;
					}
				}
			}
			else
			{
				for (int j = 0; j < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; j++)
				{
					MainController mainController4 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[j];
					if (!mainController4.player.GetButton(75) || !mainController4.player.GetButtonDown(30) || !(Time.realtimeSinceStartup - mainController4.replayEnabledTime > 0f))
					{
						continue;
					}
					RequestOrCancelReplayResult requestOrCancelReplayResult3 = RequestOrCancelReplay(mainController4);
					if (requestOrCancelReplayResult3.isSuccess)
					{
						if (requestOrCancelReplayResult3.isRequest)
						{
							isKeyboardRequest = false;
						}
						break;
					}
				}
			}
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying && isKeyboardRequest)
			{
				if (KMInput.GetKeyDown(KeyCode.Minus) || KMInput.GetAxis("Mouse ScrollWheel") < 0f)
				{
					SingletonMonoBehaviour<ReplayManager>.singleton.Slower();
				}
				if (KMInput.GetKeyDown(KeyCode.Equals) || KMInput.GetAxis("Mouse ScrollWheel") > 0f)
				{
					SingletonMonoBehaviour<ReplayManager>.singleton.Faster();
				}
			}
		}
	}

	private RequestOrCancelReplayResult RequestOrCancelReplay(MainController mainController)
	{
		RequestOrCancelReplayResult result = default(RequestOrCancelReplayResult);
		result.isSuccess = false;
		if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			if (requesterMainController == mainController)
			{
				SingletonMonoBehaviour<ReplayManager>.singleton.CancelReplay();
				result.isRequest = false;
				result.isSuccess = true;
			}
		}
		else if (SingletonMonoBehaviour<ReplayManager>.singleton.RequestReplay())
		{
			requesterMainController = mainController;
			result.isRequest = true;
			result.isSuccess = true;
		}
		return result;
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayBegan()
	{
		m_IsReplayVideoPlaying = true;
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayEnd()
	{
		m_IsReplayVideoPlaying = false;
	}
}
