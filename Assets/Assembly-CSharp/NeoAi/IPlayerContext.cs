using System;
using System.Collections.Generic;
using NeoAi.BehaviorTree;
using UnityEngine;

namespace NeoAi;

public interface IPlayerContext
{
	Vector3 GetPosition();

	Vector3 GetForward();

	Vector3 GetVelocity();

	Vector3 GetDirectToDeadZone();

	Vector3 GetHeadPosition();

	Vector3 GetLeftHipBonePosition();

	Vector3 GetRightHipBonePosition();

	Vector3 GetLeftUpperArmBonePosition();

	Vector3 GetRightUpperArmBonePosition();

	float GetHp();

	float GetPower();

	float GetHpMax();

	float GetPowerMax();

	float GetDistanceToDeadZone();

	float GetStopDistanceToTarget();

	float GetSteeringScore();

	float GetBehaviorUtility(BehaviorType behaivor);

	float GetActionRadius();

	int GetId();

	int GetTeamId();

	int GetMatchScore();

	bool IsAlive();

	bool IsJump();

	bool IsKick();

	bool IsGrabbed();

	bool IsGrabbing(IPlayerContext target);

	bool IsPunch();

	bool IsHeadbutt();

	bool IsAi();

	bool IsEnemy(IPlayerContext target);

	bool IsActionInGroup();

	bool IsReachable(IPlayerContext target, ISceneContext scene);

	bool IsReachable(IWeaponContext target, ISceneContext scene);

	bool IsWeaponGrabbed();

	bool IsClimbing();

	bool IsDeadZone();

	bool IsBarrierZone();

	bool IsDangerZone(ISceneContext scene, NavMeshTag dangerTag = NavMeshTag.MiddleDangerZone);

	bool IsDangerZone();

	bool IsUnbalance();

	bool IsWillReachingClimbNode();

	bool IsUnderAttack();

	bool IsBehaviorUsing(BehaviorType behavior);

	void CalcaulteDeadZoneInfo(ISceneContext sceneContext);

	void CalcaulteBarrierZoneInfo(ISceneContext sceneContext);

	void CalcaulteDangerZoneInfo(ISceneContext sceneContext);

	float AttackPriortyValue(IPlayerContext target);

	IPlayerContext GetLeftHandGrabingPlayer();

	IPlayerContext GetRightHandGrabingPlayer();

	INavPathContext GetNavPathContext();

	IWeaponContext GetWeapon();

	IDifficultyContext GetDifficultyContext();

	INormalizedUtility GetNormalizedUtilityContext();

	PhysicCharacterController.CharacterBasicState GetCharacterBasicState();

	Disposition GetDisposition();

	Transform GetSolidTransform();

	Dictionary<IPlayerContext, PlayerContextWithDistance> GetAllEnemys();

	void GetAllEnemys(List<IPlayerContext> result, float radius);

	void AddEnemy(IPlayerContext playerContext);

	void RemoveEnemy(IPlayerContext playerContext);

	void AddAction(Action action, float timeGap);
}
