using System.Collections;
using Character;
using UnityEngine;

public class PlungerSqueeze : MonoBehaviour, CharacterListManager.ICharacterCallbacks
{
	public Transform[] bones;

	private float endBoneDefaultDis;

	private Vector3 bone0DefaultLocalScale;

	public ConfigurableJoint joint;

	public Collider squeezeCollider;

	public Rigidbody squeezeRigidbody;

	private CharacterListManager clm;

	private void Start()
	{
		bones[2].parent = bones[0].parent;
		endBoneDefaultDis = Vector3.Distance(bones[2].position, bones[0].position);
		bone0DefaultLocalScale = bones[0].localScale;
		clm = SingletonMonoBehaviour<CharacterListManager>.singleton;
		clm.AddCharacterCallback(this);
		squeezeRigidbody.maxDepenetrationVelocity = 1f;
		foreach (MainController allPlayers in clm.allPlayersList)
		{
			DisableCollisionWithCharacter(allPlayers.physicCharacterController);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			squeezeCollider.material = new PhysicMaterial
			{
				dynamicFriction = 0f,
				staticFriction = 0f,
				bounciness = 0f,
				frictionCombine = PhysicMaterialCombine.Multiply
			};
		}
	}

	private void OnDestroy()
	{
		if (clm != null)
		{
			clm.RemoveCharacterCallback(this);
		}
	}

	private void LateUpdate()
	{
		bones[0].rotation = bones[2].rotation;
		float num = Vector3.Distance(bones[2].position, bones[0].position) / endBoneDefaultDis;
		bones[0].localScale = new Vector3(bone0DefaultLocalScale.x, bone0DefaultLocalScale.y * num, bone0DefaultLocalScale.z);
	}

	private IEnumerator SetYMotion()
	{
		int t = 100;
		while (t > 0)
		{
			t--;
			yield return null;
		}
		joint.yMotion = ConfigurableJointMotion.Limited;
	}

	private void DisableCollisionWithCharacter(PhysicCharacterController pcc)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		foreach (GameObject allBodyPart in pcc.AllBodyParts)
		{
			Physics.IgnoreCollision(allBodyPart.GetComponent<Collider>(), squeezeCollider, ignore: true);
		}
	}

	private IEnumerator DisableCollisionLater(MainController mc)
	{
		int t = 10;
		while (t > 0)
		{
			t--;
			yield return null;
		}
		DisableCollisionWithCharacter(mc.physicCharacterController);
	}

	public void OnCharacterAdded(MainController mainController)
	{
		StartCoroutine(DisableCollisionLater(mainController));
	}

	public void OnCharacterRemoved(MainController mainController)
	{
	}
}
