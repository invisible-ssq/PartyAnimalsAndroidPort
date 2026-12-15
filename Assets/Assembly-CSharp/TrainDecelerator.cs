using System.Collections.Generic;
using Character;
using UnityEngine;

public class TrainDecelerator : MonoBehaviour
{
	public Transform trainTransform;

	public Rigidbody trainRigidbody;

	public float characterDecelerationSpeed = 0.3f;

	private CharacterCollecterInTrigger m_CharacterCollecterInTrigger;

	private void Awake()
	{
		m_CharacterCollecterInTrigger = base.gameObject.AddComponent<CharacterCollecterInTrigger>();
	}

	private void FixedUpdate()
	{
		Vector3 position = trainTransform.position;
		foreach (KeyValuePair<MainController, List<Rigidbody>> item in m_CharacterCollecterInTrigger.mainConToRbDic)
		{
			if (item.Key != null && item.Key.GetIsCharacterDead())
			{
				position += trainTransform.right * (characterDecelerationSpeed * Time.fixedUnscaledDeltaTime);
			}
		}
		if (position != trainTransform.position && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			trainRigidbody.MovePosition(position);
		}
	}
}
