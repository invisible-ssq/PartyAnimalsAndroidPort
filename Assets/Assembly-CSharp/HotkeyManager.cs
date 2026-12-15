using System.Diagnostics;
using Character;
using Network;
using Recreate.Scripts.Core.Managers;
using Recreate.Scripts.Network.DeJitter;
using Recreate.Scripts.Utilities;
using UnityEngine;

public class HotkeyManager : SingletonMonoBehaviour<HotkeyManager>
{
	public bool hotkeyEnabled;

	private GameObject m_TextOnGui;

	private LogHelper m_LogHelper;

	private CamHolderRotator m_CamHolderRotator;

	private void Start()
	{
		if (!HelperUtil.IsRedPillExist())
		{
			Object.Destroy(this);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			hotkeyEnabled = true;
		}
	}

	public void UpdateLogic()
	{
		if (KMInput.GetKey(KeyCode.LeftControl) && KMInput.GetKey(KeyCode.LeftShift) && KMInput.GetKeyDown(KeyCode.O))
		{
			hotkeyEnabled = !hotkeyEnabled;
			if (m_TextOnGui == null)
			{
				m_TextOnGui = new GameObject("HotkeyGui");
				m_TextOnGui.AddComponent<HotkeyOnGui>();
			}
			m_TextOnGui.SetActive(value: true);
			m_TextOnGui.GetComponent<HotkeyOnGui>().hintTextTimer = 3f;
		}
		if (!hotkeyEnabled)
		{
			return;
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			foreach (MainController allControlledCharacter in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
			{
				CharacterInputPlayer player = allControlledCharacter.player;
				if (player.GetButton(32))
				{
					if (player.GetButtonDown(2))
					{
						allControlledCharacter.PlayRandomMoves(0);
					}
					if (player.GetButtonDown(4))
					{
						allControlledCharacter.PlayRandomMoves(1);
					}
					if (player.GetButtonDown(3))
					{
						allControlledCharacter.PlayRandomMoves(2);
					}
					if (player.GetButtonDown(5))
					{
						allControlledCharacter.PlayRandomMoves(3);
					}
					return;
				}
			}
		}
		if (SingletonMonoBehaviour<LocalTest>.singleton != null)
		{
			if (KMInput.GetKeyDown(KeyCode.T))
			{
				SingletonMonoBehaviour<LocalTest>.singleton.gameObject.transform.localScale = ((SingletonMonoBehaviour<LocalTest>.singleton.gameObject.transform.localScale == Vector3.zero) ? Vector3.one : Vector3.zero);
			}
			if (KMInput.GetKeyDown(KeyCode.Alpha0))
			{
				SingletonMonoBehaviour<LocalTest>.singleton.OnSpawnCharacterClicked();
			}
			if (m_CamHolderRotator == null)
			{
				m_CamHolderRotator = Object.FindObjectOfType<CamHolderRotator>();
			}
			if (m_CamHolderRotator != null && m_CamHolderRotator.currentDebugState == CamHolderRotator.DebugState.Normal)
			{
				if (KMInput.GetKeyDown(KeyCode.R))
				{
					SingletonMonoBehaviour<LocalTest>.singleton.OnRespawnCharacterClicked();
				}
				if (KMInput.GetKeyDown(KeyCode.Alpha1))
				{
					StartCoroutine(SingletonMonoBehaviour<LocalTest>.singleton.RespawnCharacter(0));
				}
				if (KMInput.GetKeyDown(KeyCode.Alpha2))
				{
					StartCoroutine(SingletonMonoBehaviour<LocalTest>.singleton.RespawnCharacter(1));
				}
				if (KMInput.GetKeyDown(KeyCode.Alpha3))
				{
					StartCoroutine(SingletonMonoBehaviour<LocalTest>.singleton.RespawnCharacter(2));
				}
				if (KMInput.GetKeyDown(KeyCode.Alpha4))
				{
					StartCoroutine(SingletonMonoBehaviour<LocalTest>.singleton.RespawnCharacter(3));
				}
			}
		}
		if (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl))
		{
			if (KMInput.GetKeyDown(KeyCode.F))
			{
				if (BoltNetwork.isClient)
				{
					EventSender.SendClientToServerEvent(ServerEventId.FreezeAi);
				}
				else
				{
					SingletonMonoBehaviour<CharacterListManager>.singleton.FreezeAllAi(freeze: true);
				}
			}
			else if (KMInput.GetKeyDown(KeyCode.C))
			{
				UnityEngine.Debug.LogFormat("[HotkeyManager] mousePosition:{0}, Cursor.visible:{1}", KMInput.mousePosition, Cursor.visible);
			}
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			if (!SingletonMonoBehaviour<BaseGameController>.singleton.isDisabled && !SingletonMonoBehaviour<BaseGameController>.singleton.isSleeping && (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.T) && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.WinnerGenerated)
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.ForceEndGame();
			}
			if (BoltNetwork.isClient && (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.T))
			{
				EventSender.SendClientToServerEvent(ServerEventId.EndGame);
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.N))
		{
			for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
			{
				MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
				CharacterStates component = mainController.GetComponent<CharacterStates>();
				UnityEngine.Debug.LogErrorFormat("[StaticGameInfo] character:{0}, health:{1}", mainController, component.Health);
			}
		}
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
		{
			if (KMInput.GetKeyDown(KeyCode.B))
			{
				SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.Faint, usingTimeScale: false, 5f);
			}
			if (KMInput.GetKeyDown(KeyCode.N))
			{
				SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.EndGame, usingTimeScale: false, 5f);
			}
			if (KMInput.GetKeyDown(KeyCode.M))
			{
				SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.Faint, usingTimeScale: true, 5f);
			}
			if (KMInput.GetKeyDown(KeyCode.Comma))
			{
				SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.RequestSlowMotion(HeoSlowMotionManager.Style.EndGame, usingTimeScale: true, 5f);
			}
		}
		if (SingletonMonoBehaviour<MissileController>.singleton != null && KMInput.GetKeyDown(KeyCode.Keypad1))
		{
			SingletonMonoBehaviour<MissileController>.singleton.LaunchRandomMissile();
		}
		if (SingletonMonoBehaviour<ShockWave>.singleton != null)
		{
			if (KMInput.GetKeyDown(KeyCode.F))
			{
				SingletonMonoBehaviour<ShockWave>.singleton.windForcedOn = !SingletonMonoBehaviour<ShockWave>.singleton.windForcedOn;
			}
			if (SingletonMonoBehaviour<ShockWave>.singleton.windForcedOn)
			{
				SingletonMonoBehaviour<ShockWave>.singleton.intensity = 100f;
				SingletonMonoBehaviour<ShockWave>.singleton.SetBurstIntensity();
				return;
			}
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && BoltNetwork.isClient && (KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.K))
		{
			EventSender.SendClientToServerEvent(ServerEventId.RequestAllLogText);
		}
		if ((KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.Q))
		{
			if (m_LogHelper == null)
			{
				m_LogHelper = Object.FindObjectOfType<LogHelper>();
			}
			if (m_LogHelper != null)
			{
				Process.Start(m_LogHelper.logRealPathname);
			}
		}
		if (HeoDejitterManager.Singleton != null && KMInput.GetKeyDown(KeyCode.Alpha0))
		{
			HeoDejitterManager.Singleton.isDebugEnabled = !HeoDejitterManager.Singleton.isDebugEnabled;
		}
		if (!KMInput.GetKey(KeyCode.LeftControl) || !KMInput.GetKey(KeyCode.LeftShift))
		{
			return;
		}
		if (KMInput.GetKeyDown(KeyCode.F1))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Head Process");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int j = 0; j < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; j++)
				{
					MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[j];
					if (mainController2 != null)
					{
						CharacterSoundManager component2 = mainController2.GetComponent<CharacterSoundManager>();
						if (component2 != null)
						{
							component2.printHeadProcess = !component2.printHeadProcess;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F2))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Body Process");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int k = 0; k < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; k++)
				{
					MainController mainController3 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[k];
					if (mainController3 != null)
					{
						CharacterSoundManager component3 = mainController3.GetComponent<CharacterSoundManager>();
						if (component3 != null)
						{
							component3.printBodyProcess = !component3.printBodyProcess;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F3))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Hand Process");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int l = 0; l < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; l++)
				{
					MainController mainController4 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[l];
					if (mainController4 != null)
					{
						CharacterSoundManager component4 = mainController4.GetComponent<CharacterSoundManager>();
						if (component4 != null)
						{
							component4.printHandProcess = !component4.printHandProcess;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F4))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Foot Process");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int m = 0; m < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; m++)
				{
					MainController mainController5 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[m];
					if (mainController5 != null)
					{
						CharacterSoundManager component5 = mainController5.GetComponent<CharacterSoundManager>();
						if (component5 != null)
						{
							component5.printFootProcess = !component5.printFootProcess;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F5))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Head Impact");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int n = 0; n < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; n++)
				{
					MainController mainController6 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[n];
					if (mainController6 != null)
					{
						CharacterSoundManager component6 = mainController6.GetComponent<CharacterSoundManager>();
						if (component6 != null)
						{
							component6.printHeadImpact = !component6.printHeadImpact;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F6))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Body Impact");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int num = 0; num < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; num++)
				{
					MainController mainController7 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[num];
					if (mainController7 != null)
					{
						CharacterSoundManager component7 = mainController7.GetComponent<CharacterSoundManager>();
						if (component7 != null)
						{
							component7.printBodyImpact = !component7.printBodyImpact;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F7))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Hand Impact");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int num2 = 0; num2 < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; num2++)
				{
					MainController mainController8 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[num2];
					if (mainController8 != null)
					{
						CharacterSoundManager component8 = mainController8.GetComponent<CharacterSoundManager>();
						if (component8 != null)
						{
							component8.printHandImpact = !component8.printHandImpact;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F8))
		{
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Foot Impact");
			if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				for (int num3 = 0; num3 < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; num3++)
				{
					MainController mainController9 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[num3];
					if (mainController9 != null)
					{
						CharacterSoundManager component9 = mainController9.GetComponent<CharacterSoundManager>();
						if (component9 != null)
						{
							component9.printFootImpact = !component9.printFootImpact;
						}
					}
				}
			}
		}
		if (KMInput.GetKeyDown(KeyCode.F11))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponProcess = !SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponProcess;
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Weapon Process: {0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponProcess);
		}
		if (KMInput.GetKeyDown(KeyCode.F12))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponImpact = !SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponImpact;
			UnityEngine.Debug.LogErrorFormat("[HotkeyManager] Sound Debug Weapon Impact: {0}", SingletonMonoBehaviour<StaticGameInfo>.singleton.printWeaponImpact);
		}
	}
}
