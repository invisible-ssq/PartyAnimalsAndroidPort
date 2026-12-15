using System;
using System.Collections.Generic;
using UnityEngine;

public class GlobalVariables
{
	public enum GameMode
	{
		Unknown,
		DeathMatch,
		CaptureTheFlag,
		RoundBase,
		Random
	}

	public enum GameModeType
	{
		Unknown,
		RandomSolo,
		RandomTeam,
		DeathMatchSolo,
		DeathMatchTeamMode,
		RoundBaseSolo,
		CaptureTheFlagTeamMode
	}

	public enum GameModeTeamType
	{
		Unknown,
		Random,
		Solo,
		Team
	}

	public enum AiDifficulty
	{
		Normal,
		Easy,
		Hard
	}

	public static readonly Color kTeam1Color = new Color(1f, 36f / 85f, 36f / 85f, 1f);

	public static readonly Color kTeam2Color = new Color(39f / 85f, 0.6431373f, 0.94509804f, 1f);

	public const int kNameMinLength = 2;

	public const int kNameMaxLength = 12;

	public const string kMultiLocalGamerNameFormat = "{0} · P{1}";

	public const string kResolution = "Resolution";

	public const string kUserAgreementKey = "UserAgreement";

	public const string kTutorialKey = "Tutorial";

	public const string kDefaultAccountPortraitShortCode = "200";

	public const int kMinTeamNumToFight = 2;

	public const string kTeamNameBase = "Team";

	public const int kTeamIndexDefault = 0;

	public const int kTeamIndex1 = 1;

	public const int kTeamIndex2 = 2;

	public const string kTeamNameDefault = "Team0";

	public const string kTeamName1 = "Team1";

	public const string kTeamName2 = "Team2";

	public const int kMaxLocalCharacterNum = 4;

	public const int kMaxCharacterNum = 8;

	public const int kMaxObserverNum = 4;

	public const int kMaxGamerNum = 12;

	public const string kMenuSceneName = "Menu";

	public const string kHallSceneName = "HallScene";

	public const string kNetworkDefaultSceneName = "NetworkDefaultScene";

	public const string kVoteSceneName = "VoteScene";

	public const string kRoomSceneName = "RoomScene";

	public const string kTutorialSceneName = "000_Tutorial";

	public const string kRandom = "Random";

	public const string kUiScoreboardScene = "Ichiban-Background";

	public const string kMenuSofaScene = "U2001_Menu_Sofa";

	public const string kScoreBoardBackgroundScene = "ScoreBoard3DBackground";

	public const string kLocalClientId = "LocalClientId";

	public const string kAiClientId = "AiClientId";

	public const int kAiCount = 0;

	public const int kTeam1StartIndex = 1;

	public const int kTeam2StartIndex = 2;

	public const int kTeamPlayerNum = 4;

	public const int kObserverStartIndex = 9;

	public const int kObserverEndIndex = 13;

	public const int kRoomIndexDefault = 0;

	public static int[] kTeam1RoomIndexArray = new int[4] { 1, 3, 5, 7 };

	public static int[] kTeam2RoomIndexArray = new int[4] { 2, 4, 6, 8 };

	public static int[] kSpectatorRoomIndexArray = new int[4] { 9, 10, 11, 12 };

	public const int kPasswordNumberCount = 4;

	public static int kReplayTime = 10;

	public const int kRoomNameMaxLength = 40;

	public const int kSoloSkinColorNum = 8;

	public const int kTeamSkinColorNum = 1;

	public const string kSoloSkinColorNameFormat = "{0}-Solo-{1}";

	public const string kTeamSkinColorNameFormat = "{0}-Team{1}-{2}";

	public const int kJoinGameMinTime = 7;

	public static Dictionary<GameMode, bool> kSupportsSoloAndTeam = new Dictionary<GameMode, bool>
	{
		{
			GameMode.DeathMatch,
			true
		},
		{
			GameMode.RoundBase,
			false
		},
		{
			GameMode.CaptureTheFlag,
			false
		}
	};

	public const string kDeathMatchLowerCaseStr = "Fight Club";

	public const string kCaptureTheFlagLowerCaseStr = "Snatch Squad";

	public const string kLastStandLowerCaseStr = "Last Stand";

	public const string kDeathMatchUpperCaseStr = "FIGHT CLUB";

	public const string kCaptureTheFlagUpperCaseStr = "SNATCH SQUAD";

	public const string kLastStandUpperCaseStr = "LAST STAND";

	public const string kSoloStr = "SOLO FIGHT";

	public const string kTeamStr = "TEAM FIGHT";

	private const string kDeathMatchSoloStr = "GameModes/Fight Club - Solo";

	private const string kDeathMatchTeamStr = "GameModes/Fight Club - Team";

	private const string kRoundBaseSoloStr = "GameModes/Last Stand";

	private const string kCaptureTheFlagStr = "GameModes/Snatch Squad";

	private const string kRandomStr = "GameModes/Random";

	public const string kUiCancelIconDescriptionForBack = "Hint/Back";

	public const string kUiGamerMenuDescriptionForMenu = "Hint/Menu";

	public const string kUiGamerMenuDescriptionForBanSlot = "Hint/Ban Slot";

	public const string kUiGamerMenuDescriptionForOpenSlot = "Hint/Open Slot";

	public static readonly Vector3 kScoreboardPosInGame = new Vector3(0f, 82f, 0f);

	public static readonly Guid[] s_XboxHardwareGuids = new Guid[2]
	{
		new Guid("d74a350e-fe8b-4e9e-bbcd-efff16d34115"),
		new Guid("19002688-7406-4f4a-8340-8d25335406c8")
	};

	public static readonly Guid[] s_PlayStationHardwareGuids = new Guid[2]
	{
		new Guid("71dfe6c8-9e81-428f-a58e-c7e664b7fbed"),
		new Guid("cd9718bf-a87a-44bc-8716-60a0def28a9f")
	};

	public static int kReplayFixUpdateLength => kReplayTime * 100;

	public static string GameModeTypeToString(GameModeType gameModeType)
	{
		return gameModeType switch
		{
			GameModeType.DeathMatchSolo => "GameModes/Fight Club - Solo", 
			GameModeType.DeathMatchTeamMode => "GameModes/Fight Club - Team", 
			GameModeType.RoundBaseSolo => "GameModes/Last Stand", 
			GameModeType.CaptureTheFlagTeamMode => "GameModes/Snatch Squad", 
			GameModeType.RandomSolo => "GameModes/Random", 
			GameModeType.RandomTeam => "GameModes/Random", 
			_ => string.Empty, 
		};
	}

	public static int GetVictoryPlayerNum(int count)
	{
		switch (count)
		{
		case 1:
		case 2:
		case 3:
		case 4:
			return 1;
		case 5:
		case 6:
			return 2;
		case 7:
		case 8:
			return 3;
		default:
			return 0;
		}
	}
}
