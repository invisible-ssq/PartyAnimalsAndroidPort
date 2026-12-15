using System.Text;
using RecreateMLAgents;
using RecreateMLAgents.Compete;
using TMPro;
using UnityEngine;

public class TrainerInfo : MonoBehaviour
{
	private TextMeshProUGUI m_TextMeshProUGUI;

	private PartyAnimalsAgent.AgentType m_AgentType;

	private void Start()
	{
		m_TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
		m_AgentType = SingletonMonoBehaviour<BaseAgentTrainer>.singleton.agentType;
	}

	private void Update()
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (m_AgentType)
		{
		case PartyAnimalsAgent.AgentType.Headbutt:
		{
			HeadbuttAgentTrainer headbuttAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as HeadbuttAgentTrainer;
			HeadbuttAgent headbuttAgent = headbuttAgentTrainer.headbuttAgent;
			if (headbuttAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{headbuttAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"closeToEnemyUtil.totalDistance:{headbuttAgent.closeToEnemyUtil.totalDistance}\n");
				stringBuilder.Append($"closeToEnemyUtil.currentDistance:{headbuttAgent.closeToEnemyUtil.currentDistance}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.Grab:
		{
			GrabAgentTrainer grabAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as GrabAgentTrainer;
			GrabAgent grabAgent = grabAgentTrainer.grabAgent;
			if (grabAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{grabAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"closeToEnemyUtil.totalDistance:{grabAgent.closeToEnemyUtil.totalDistance}\n");
				stringBuilder.Append($"closeToEnemyUtil.currentDistance:{grabAgent.closeToEnemyUtil.currentDistance}\n");
				stringBuilder.Append($"isGrabbingCharacter:{grabAgent.isGrabbingCharacter}\n");
				stringBuilder.Append($"enemyToDeadZoneUtil.totalDistance:{grabAgent.enemyToDeadZoneUtil.totalDistance}\n");
				stringBuilder.Append($"enemyToDeadZoneUtil.currentDistance:{grabAgent.enemyToDeadZoneUtil.currentDistance}\n");
				stringBuilder.Append($"magnitude:{grabAgent.selfToDeadZoneOffsetXZ.magnitude}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.Punch:
		{
			PunchAgentTrainer punchAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as PunchAgentTrainer;
			PunchAgent punchAgent = punchAgentTrainer.punchAgent;
			if (punchAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{punchAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"closeToEnemyUtil.totalDistance:{punchAgent.closeToEnemyUtil.totalDistance}\n");
				stringBuilder.Append($"closeToEnemyUtil.currentDistance:{punchAgent.closeToEnemyUtil.currentDistance}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.HeavyPunchPose:
		{
			HeavyPunchPoseTrainer heavyPunchPoseTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as HeavyPunchPoseTrainer;
			HeavyPunchPoseAgent heavyPunchPoseAgent = heavyPunchPoseTrainer.heavyPunchPoseAgent;
			if (heavyPunchPoseAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{heavyPunchPoseAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"lastCallbackFrame:{heavyPunchPoseAgent.lastCallbackFrame}\n");
				stringBuilder.Append($"lastRecognizePoseFrame:{heavyPunchPoseTrainer.lastRecognizePoseFrame}\n");
				stringBuilder.Append($"frameDelay:{heavyPunchPoseTrainer.lastRecognizePoseFrame - heavyPunchPoseAgent.lastCallbackFrame}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.Kick:
		{
			KickAgentTrainer kickAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as KickAgentTrainer;
			KickAgent kickAgent = kickAgentTrainer.kickAgent;
			if (kickAgent != null)
			{
				stringBuilder.Append($"CumulativeRewardA:{kickAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"totalDistance:{kickAgent.closeToEnemyUtil.totalDistance}\n");
				stringBuilder.Append($"currentDistance:{kickAgent.closeToEnemyUtil.currentDistance}\n");
				stringBuilder.Append($"velocityToEnemyDir:{kickAgent.velocityToEnemyDir}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.KickCompete:
		{
			KickCompeteAgentTrainer kickCompeteAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as KickCompeteAgentTrainer;
			KickCompeteAgent kickCompeteAgentA = kickCompeteAgentTrainer.kickCompeteAgentA;
			if (kickCompeteAgentA != null)
			{
				stringBuilder.Append($"CumulativeRewardA:{kickCompeteAgentA.GetCumulativeReward()}\n");
				stringBuilder.Append($"healthForDisplayA:{kickCompeteAgentA.mainController.healthForDisplay}\n");
			}
			KickCompeteAgent kickCompeteAgentB = kickCompeteAgentTrainer.kickCompeteAgentB;
			if (kickCompeteAgentB != null)
			{
				stringBuilder.Append($"CumulativeRewardB:{kickCompeteAgentB.GetCumulativeReward()}\n");
				stringBuilder.Append($"healthForDisplayB:{kickCompeteAgentB.mainController.healthForDisplay}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.LastStand:
		{
			LastStandTrainer lastStandTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as LastStandTrainer;
			LastStandAgent lastStandAgent = lastStandTrainer.lastStandAgent;
			if (lastStandAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{lastStandAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"StepCount:{lastStandAgent.StepCount}\n");
				stringBuilder.Append($"powerForDisplay:{lastStandAgent.mainController.powerForDisplay}\n");
				stringBuilder.Append($"actionType:{lastStandAgent.actionType}\n");
				stringBuilder.Append($"enemy health:{lastStandTrainer.enemy.characterStates.Health}\n");
				stringBuilder.Append($"enemy isConscious:{lastStandTrainer.enemy.characterStates.isConscious}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.LastStandCompete:
		{
			LastStandCompeteAgentTrainer lastStandCompeteAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as LastStandCompeteAgentTrainer;
			LastStandCompeteAgent lastStandCompeteAgentA = lastStandCompeteAgentTrainer.lastStandCompeteAgentA;
			if (lastStandCompeteAgentA != null)
			{
				stringBuilder.Append($"CumulativeRewardA:{lastStandCompeteAgentA.GetCumulativeReward()}\n");
				stringBuilder.Append($"actionTypeA:{lastStandCompeteAgentA.actionType}\n");
				stringBuilder.Append($"healthForDisplayA:{lastStandCompeteAgentA.mainController.healthForDisplay}\n");
				stringBuilder.Append($"powerForDisplayA:{lastStandCompeteAgentA.mainController.powerForDisplay}\n");
				stringBuilder.Append($"isConsciousA:{lastStandCompeteAgentA.mainController.characterStates.isConscious}\n");
			}
			LastStandCompeteAgent lastStandCompeteAgentB = lastStandCompeteAgentTrainer.lastStandCompeteAgentB;
			if (lastStandCompeteAgentB != null)
			{
				stringBuilder.Append($"CumulativeRewardB:{lastStandCompeteAgentB.GetCumulativeReward()}\n");
				stringBuilder.Append($"actionTypeB:{lastStandCompeteAgentB.actionType}\n");
				stringBuilder.Append($"healthForDisplayB:{lastStandCompeteAgentB.mainController.healthForDisplay}\n");
				stringBuilder.Append($"powerForDisplayB:{lastStandCompeteAgentB.mainController.powerForDisplay}\n");
				stringBuilder.Append($"isConsciousB:{lastStandCompeteAgentB.mainController.characterStates.isConscious}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.AwayFromPoison:
		{
			AwayFromPoisonAgentTrainer awayFromPoisonAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as AwayFromPoisonAgentTrainer;
			AwayFromPoisonAgent awayFromPoisonAgent = awayFromPoisonAgentTrainer.awayFromPoisonAgent;
			if (awayFromPoisonAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{awayFromPoisonAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"StepCount:{awayFromPoisonAgent.StepCount}\n");
				stringBuilder.Append($"poisonRadius:{awayFromPoisonAgent.poisonRadius}\n");
				stringBuilder.Append($"healthForDisplay:{awayFromPoisonAgent.mainController.healthForDisplay}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.GotoPos:
		{
			GotoPosAgentTrainer gotoPosAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as GotoPosAgentTrainer;
			GotoPosAgent gotoPosAgent = gotoPosAgentTrainer.gotoPosAgent;
			if (gotoPosAgent != null)
			{
				stringBuilder.Append($"CumulativeReward:{gotoPosAgent.GetCumulativeReward()}\n");
				stringBuilder.Append($"totalDistance:{gotoPosAgent.closeToPosUtil.totalDistance}\n");
				stringBuilder.Append($"currentDistance:{gotoPosAgent.closeToPosUtil.currentDistance}\n");
				stringBuilder.Append($"currentDesIndex:{gotoPosAgentTrainer.currentDesIndex}\n");
				stringBuilder.Append($"currentStepTime:{gotoPosAgentTrainer.currentStepTime}\n");
				stringBuilder.Append("hipHitGo:" + gotoPosAgent.hipHitGo?.name + "\n");
				stringBuilder.Append("headHitGo:" + gotoPosAgent.headHitGo?.name + "\n");
				stringBuilder.Append($"MoveX:{gotoPosAgent.mainController.physicCharacterController.MoveX}\n");
				stringBuilder.Append($"MoveY:{gotoPosAgent.mainController.physicCharacterController.MoveY}\n");
				stringBuilder.Append($"grab:{gotoPosAgent.mainController.physicCharacterController.Grab}\n");
				stringBuilder.Append($"jump:{gotoPosAgent.mainController.physicCharacterController.Jump}\n");
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.LongRangeWeapon:
		{
			LongRangeWeaponAgentTrainer2 longRangeWeaponAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as LongRangeWeaponAgentTrainer2;
			LongRangeWeaponAgent2 agent = longRangeWeaponAgentTrainer.agent;
			if (agent != null)
			{
				stringBuilder.AppendLine($"Reward: {agent.GetCumulativeReward()}");
				stringBuilder.AppendLine($"Current Phase: {agent.currPhase}");
				switch (agent.currPhase)
				{
				default:
					stringBuilder.AppendLine($"To Weapon: {agent.distToWeaponUtil.dirVec.normalized}");
					break;
				case 1:
					stringBuilder.AppendLine($"Run Away Dir: {agent.distToEnemyUtil.dirVec.normalized * -1f}");
					break;
				case 2:
					stringBuilder.AppendLine($"To Enemy (8-Dir): {agent.phase2CurrDir}");
					break;
				case 3:
					stringBuilder.AppendLine($"Run Toward Dir: {agent.distToEnemyUtil.dirVec.normalized}");
					break;
				}
				if (agent.selfToThrowPosOffset.magnitude < 2f)
				{
					stringBuilder.AppendLine($"To Edge: {agent.selfToThrowPosOffset.normalized}");
				}
			}
			break;
		}
		case PartyAnimalsAgent.AgentType.HurtEachOther:
		{
			HurtEachOtherAgentTrainer hurtEachOtherAgentTrainer = SingletonMonoBehaviour<BaseAgentTrainer>.singleton as HurtEachOtherAgentTrainer;
			HurtEachOtherAgent hurtEachOtherAgentA = hurtEachOtherAgentTrainer.hurtEachOtherAgentA;
			if (hurtEachOtherAgentA != null)
			{
				stringBuilder.Append($"CumulativeRewardA:{hurtEachOtherAgentA.GetCumulativeReward()}\n");
				stringBuilder.Append($"healthForDisplayA:{hurtEachOtherAgentA.mainController.healthForDisplay}\n");
				stringBuilder.Append($"isConsciousA:{hurtEachOtherAgentA.mainController.characterStates.isConscious}\n");
			}
			HurtEachOtherAgent hurtEachOtherAgentB = hurtEachOtherAgentTrainer.hurtEachOtherAgentB;
			if (hurtEachOtherAgentB != null)
			{
				stringBuilder.Append($"CumulativeRewardB:{hurtEachOtherAgentB.GetCumulativeReward()}\n");
				stringBuilder.Append($"healthForDisplayB:{hurtEachOtherAgentB.mainController.healthForDisplay}\n");
				stringBuilder.Append($"isConsciousB:{hurtEachOtherAgentB.mainController.characterStates.isConscious}\n");
			}
			break;
		}
		}
		m_TextMeshProUGUI.text = stringBuilder.ToString();
	}
}
