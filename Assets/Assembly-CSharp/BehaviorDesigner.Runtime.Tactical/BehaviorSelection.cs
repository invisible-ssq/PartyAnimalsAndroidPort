using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public class BehaviorSelection : MonoBehaviour
{
	private enum BehaviorSelectionType
	{
		Attack,
		Charge,
		MarchingFire,
		Flank,
		Ambush,
		ShootAndScoot,
		Leapfrog,
		Surround,
		Defend,
		Hold,
		Retreat,
		Reinforcements,
		Last
	}

	public GameObject agentGroup;

	public GameObject enemyGroup;

	public GameObject defendObject;

	public GUISkin descriptionGUISkin;

	private Dictionary<int, List<BehaviorTree>> agentBehaviorTreeGroup = new Dictionary<int, List<BehaviorTree>>();

	private Dictionary<int, List<BehaviorTree>> enemyBehaviorTreeGroup = new Dictionary<int, List<BehaviorTree>>();

	private Health[] enemyHealth;

	private BehaviorSelectionType selectionType = BehaviorSelectionType.Attack;

	private BehaviorSelectionType prevSelectionType = BehaviorSelectionType.Attack;

	public void Start()
	{
		for (int i = 0; i < agentGroup.transform.childCount; i++)
		{
			Transform child = agentGroup.transform.GetChild(i);
			BehaviorTree[] components = child.GetComponents<BehaviorTree>();
			for (int j = 0; j < components.Length; j++)
			{
				int group = components[j].Group;
				if (!agentBehaviorTreeGroup.TryGetValue(group, out var value))
				{
					value = new List<BehaviorTree>();
					agentBehaviorTreeGroup.Add(group, value);
				}
				value.Add(components[j]);
			}
		}
		enemyHealth = enemyGroup.GetComponentsInChildren<Health>();
		BehaviorTree[] componentsInChildren = enemyGroup.GetComponentsInChildren<BehaviorTree>();
		for (int k = 0; k < componentsInChildren.Length; k++)
		{
			if (enemyBehaviorTreeGroup.TryGetValue(componentsInChildren[k].Group, out var value2))
			{
				value2.Add(componentsInChildren[k]);
				continue;
			}
			value2 = new List<BehaviorTree>();
			value2.Add(componentsInChildren[k]);
			enemyBehaviorTreeGroup[componentsInChildren[k].Group] = value2;
		}
		SelectionChanged();
	}

	public void OnGUI()
	{
		GUILayout.BeginVertical(GUILayout.Width(300f));
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("<-"))
		{
			prevSelectionType = selectionType;
			selectionType = (BehaviorSelectionType)((int)(selectionType - 1) % 12);
			if (selectionType < BehaviorSelectionType.Attack)
			{
				selectionType = BehaviorSelectionType.Reinforcements;
			}
			SelectionChanged();
		}
		GUILayout.Box(SplitCamelCase(selectionType.ToString()), GUILayout.Width(220f));
		if (GUILayout.Button("->"))
		{
			prevSelectionType = selectionType;
			selectionType = (BehaviorSelectionType)((int)(selectionType + 1) % 12);
			SelectionChanged();
		}
		GUILayout.EndHorizontal();
		GUILayout.Box(Description(), descriptionGUISkin.box);
		GUILayout.EndVertical();
	}

	private string Description()
	{
		string result = "";
		switch (selectionType)
		{
		case BehaviorSelectionType.Attack:
			result = "Moves to the closest target and starts attacking as soon as the agent is within distance.";
			break;
		case BehaviorSelectionType.Charge:
			result = "Charges towards the target. The agents will start attacking when they are done charging.";
			break;
		case BehaviorSelectionType.MarchingFire:
			result = "Move towards the target. The agents will start attacking when they are within distance.";
			break;
		case BehaviorSelectionType.Flank:
			result = "Flanks the target from the left and right.";
			break;
		case BehaviorSelectionType.Ambush:
			result = "Wait for the group of targets to pass before attacking.";
			break;
		case BehaviorSelectionType.ShootAndScoot:
			result = "Attacks the target and moves position after a short amount of time.";
			break;
		case BehaviorSelectionType.Leapfrog:
			result = "Search for the target by forming two groups and leapfrogging each other. Both groups will start attacking as soon as the target is within sight";
			break;
		case BehaviorSelectionType.Surround:
			result = "Surrounds the enemy and starts to attack after all agents are in position";
			break;
		case BehaviorSelectionType.Retreat:
			result = "Retreats in the opposite direction of the target";
			break;
		case BehaviorSelectionType.Defend:
			result = "Defends the object within a defend radius. Will seek and attack a target within a specified radius";
			break;
		case BehaviorSelectionType.Hold:
			result = "Defends the object within a defend radius. Will seek and attack a target for as long as it takes";
			break;
		case BehaviorSelectionType.Reinforcements:
			result = "The attacking agent will request for reinforcements after waiting a moment. The reinforcement agents will move towards the requesting agent and start attacking the targets when within distnace.";
			break;
		}
		return result;
	}

	private void SelectionChanged()
	{
		StopCoroutine("EnableBehavior");
		for (int i = 0; i < agentBehaviorTreeGroup[(int)prevSelectionType].Count; i++)
		{
			agentBehaviorTreeGroup[(int)prevSelectionType][i].DisableBehavior();
		}
		if (enemyBehaviorTreeGroup.ContainsKey((int)prevSelectionType))
		{
			List<BehaviorTree> list = enemyBehaviorTreeGroup[(int)prevSelectionType];
			for (int j = 0; j < list.Count; j++)
			{
				list[j].DisableBehavior();
			}
		}
		StartCoroutine("EnableBehavior");
	}

	private static string SplitCamelCase(string s)
	{
		Regex regex = new Regex("(?<=[A-Z])(?=[A-Z][a-z])|(?<=[^A-Z])(?=[A-Z])|(?<=[A-Za-z])(?=[^A-Za-z])", RegexOptions.IgnorePatternWhitespace);
		s = regex.Replace(s, " ");
		return (char.ToUpper(s[0]) + s.Substring(1)).Trim();
	}

	private IEnumerator EnableBehavior()
	{
		defendObject.SetActive(value: false);
		switch (selectionType)
		{
		case BehaviorSelectionType.Attack:
		case BehaviorSelectionType.Charge:
		case BehaviorSelectionType.MarchingFire:
		case BehaviorSelectionType.Flank:
			SetPosRot(new Vector3(-16.85f, 0f, 38.9f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, 58.75f), new Vector3(0f, 180f, 0f), new Vector3(-12.8f, 36.75f, 43.35f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.Ambush:
			SetPosRot(new Vector3(33.75f, 0f, -13.05f), new Vector3(0f, 270f, 0f), new Vector3(29.9f, 0f, -4.5f), new Vector3(0f, 180f, 0f), new Vector3(30f, 36.75f, -15f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-1.75f, 0f, -7.66f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-1.1f, 0f, -5.6f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.ShootAndScoot:
			SetPosRot(new Vector3(-20.25f, 0f, -16.87f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, -4.5f), new Vector3(0f, 180f, 0f), new Vector3(-21f, 36.75f, -12.5f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.Leapfrog:
			SetPosRot(new Vector3(-20.25f, 0f, -30.87f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, -4.5f), new Vector3(0f, 180f, 0f), new Vector3(-21f, 36.75f, -22.5f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.Surround:
			SetPosRot(new Vector3(-10f, 0f, -18.5f), new Vector3(0f, 0f, 0f), new Vector3(-10.9f, 0f, -7.25f), new Vector3(0f, 180f, 0f), new Vector3(-10.9f, 36.75f, -7.25f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.Retreat:
			SetPosRot(new Vector3(-16.85f, 0f, -2.7f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, -4.5f), new Vector3(0f, 180f, 0f), new Vector3(-21f, 36.75f, -22.5f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(0f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		case BehaviorSelectionType.Defend:
		case BehaviorSelectionType.Hold:
			defendObject.SetActive(value: true);
			SetPosRot(new Vector3(-16.85f, 0f, 38.9f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, 58.75f), new Vector3(0f, 180f, 0f), new Vector3(-12.8f, 36.75f, 43.35f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(-2f, 0f, -4.25f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-8.75f, 0f, 50f),
				new Vector3(25.1f, 0f, -7f)
			}, new Vector3[2]
			{
				new Vector3(0f, 180f, 0f),
				new Vector3(0f, 320f, 0f)
			});
			break;
		case BehaviorSelectionType.Reinforcements:
			SetPosRot(new Vector3(-16.85f, 0f, 38.9f), new Vector3(0f, 0f, 0f), new Vector3(-16.9f, 0f, 58.75f), new Vector3(0f, 180f, 0f), new Vector3(-12.8f, 36.75f, 43.35f));
			SetChildPosRot(new Vector3[5]
			{
				new Vector3(3f, 0f, 16.4f),
				new Vector3(0.55f, 0f, -5.55f),
				new Vector3(-4.1f, 0f, -3.88f),
				new Vector3(2.5f, 0f, -5.7f),
				new Vector3(-3.6f, 0f, -4.75f)
			}, new Vector3[5]
			{
				new Vector3(0f, 335f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(-1.65f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			}, new Vector3[2]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0f, 0f)
			});
			break;
		}
		yield return new WaitForSeconds(0.1f);
		int j = 0;
		while (j < enemyHealth.Length)
		{
			enemyHealth[j].ResetHealth();
			int num = j + 1;
			j = num;
		}
		if (enemyBehaviorTreeGroup.ContainsKey((int)selectionType))
		{
			List<BehaviorTree> trees = enemyBehaviorTreeGroup[(int)selectionType];
			int k = 0;
			while (k < trees.Count)
			{
				trees[k].EnableBehavior();
				int num = k + 1;
				k = num;
			}
		}
		int i = 0;
		while (i < agentBehaviorTreeGroup[(int)selectionType].Count)
		{
			agentBehaviorTreeGroup[(int)selectionType][i].EnableBehavior();
			int num = i + 1;
			i = num;
		}
	}

	private void SetPosRot(Vector3 agentGroupPosition, Vector3 agentGroupRotation, Vector3 enemyGroupPosition, Vector3 enemyGroupRotation, Vector3 cameraPosition)
	{
		agentGroup.transform.position = agentGroupPosition;
		agentGroup.transform.eulerAngles = agentGroupRotation;
		enemyGroup.transform.position = enemyGroupPosition;
		enemyGroup.transform.eulerAngles = enemyGroupRotation;
		Camera.main.transform.position = cameraPosition;
	}

	private void SetChildPosRot(Vector3[] agentPositions, Vector3[] agentRotations, Vector3[] enemyPositions, Vector3[] enemyRotations)
	{
		for (int i = 0; i < agentGroup.transform.childCount; i++)
		{
			Transform transform = agentGroup.transform.Find("Agent " + (i + 1));
			transform.localPosition = agentPositions[i];
			transform.localEulerAngles = agentRotations[i];
		}
		for (int j = 0; j < enemyGroup.transform.childCount; j++)
		{
			Transform transform2 = enemyGroup.transform.Find("Enemy " + (j + 1));
			transform2.localPosition = enemyPositions[j];
			transform2.localEulerAngles = enemyRotations[j];
		}
	}
}
