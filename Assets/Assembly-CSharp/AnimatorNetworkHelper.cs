using System.Collections.Generic;
using Bolt;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Helpers;
using UnityEngine;

public class AnimatorNetworkHelper : BaseNetworkHelper
{
	public List<string> stateNames;

	public Animator animator { get; set; }

	protected override PrefabId prefabId => BoltPrefabs.DetachedAnimatortNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		animator = GetComponent<Animator>();
	}

	protected override void OnDetachedEntityInstantiate()
	{
		((DetachedAnimatorNetworkEntity)base.entity).animatorNetworkHelper = this;
	}

	public DetachedAnimatorNetworkEntity GetDetachedSceneObjectEntity()
	{
		return (DetachedAnimatorNetworkEntity)base.entity;
	}
}
