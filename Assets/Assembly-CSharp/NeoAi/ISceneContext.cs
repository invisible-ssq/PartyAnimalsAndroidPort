using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public interface ISceneContext
{
	IPlayerContext GetPlayer(AgentId id);

	IPlayerContext GetNearestPlayer(AgentId id);

	IPlayerContext GetNearestEnemy(AgentId id);

	IPlayerContext GetGrabbingPlayer(AgentId id);

	Vector3 GetNearestSafeZone(IPlayerContext checker);

	Vector3 GetSafeZone<T>(IPlayerContext checker, Func<SafeZoneHint, T> keySelector) where T : IComparable;

	Dictionary<AgentId, IPlayerContext> GetPlayers();

	void GetPlayers(IPlayerContext checker, Func<IPlayerContext, IPlayerContext, bool> func, List<IPlayerContext> res);

	void GetOpponentMembers(Vector3 pos, int teamId, float radius, List<IPlayerContext> res);

	void GetAttackingMembers(IPlayerContext checker, List<IPlayerContext> res);

	void GetValidWeapons(Vector3 pos, float radius, List<IWeaponContext> res);

	void GetValidWeapons(List<IWeaponContext> res);

	void GetWeapons(Vector3 pos, float radius, List<IWeaponContext> res);

	void GetWeapons(List<IWeaponContext> res);

	int GetTeamCount(AgentId id);

	int GetOpponentCount(AgentId id);

	int GetTeamAliveCount(AgentId id);

	int GetOpponentAliveCount(AgentId id);

	int GetPlayerLayer(AgentId id);

	float GetSceneHeight(Vector3 point);

	bool IsEnemy(IPlayerContext a, IPlayerContext b);

	NavMeshTag GetSceneMeshTag(Vector3 point);

	TriangleMeshNode GetSceneMeshNode(Vector3 point);

	bool IsPathPossible(Vector3 worldPos);

	bool IsPathPossible(Vector3 worldPos, ref TriangleMeshNode node);

	IEnumerable<TriangleMeshNode> GetSceneNavMeshNodes(Bounds boundBox);

	IEnumerable<BoundBoxCheckResult> GetBoundBoxResults(NavMeshTag navMeshTag, Vector3 hostPos, float radius);

	void GetBoundBoxResults(NavMeshTag navMeshTag, Vector3 hostPos, List<BoundBoxCheckResult> res, ref int validlen);

	bool IsInZone(NavMeshTag navMeshTag, Vector3 pos);

	bool GetDeadZoneInfo(Vector3 pos, ref float distance, ref Vector3 direction);

	bool GetBarrierZoneInfo(Vector3 pos, Vector3 towards, ref float intensity);

	bool GetDangerZoneInfo(Vector3 pos);

	void RegisterEvent(string name, Action handler);

	void RegisterEvent<T>(string name, Action<T> handler);

	void RegisterEvent<T, U>(string name, Action<T, U> handler);

	void RegisterEvent<T, U, V>(string name, Action<T, U, V> handler);

	void UnregisterEvent(string name, Action handler);

	void UnregisterEvent<T>(string name, Action<T> handler);

	void UnregisterEvent<T, U>(string name, Action<T, U> handler);

	void UnregisterEvent<T, U, V>(string name, Action<T, U, V> handler);

	void SendEvent(string name);

	void SendEvent<T>(string name, T arg1);

	void SendEvent<T, U>(string name, T arg1, U arg2);

	void SendEvent<T, U, V>(string name, T arg1, U arg2, V arg3);

	bool IsBehaviorValidInActionMap(IPlayerContext agent, BehaviorType behavior);
}
