using Replay;
using UnityEngine;

namespace Recreate.Scripts.Network.Entities;

public class DetachedPrimitiveTypeNetworkEntity : DetachedBaseNetworkEntity
{
	public PrimitiveTypeNetworkHelper primitiveTypeNetworkHelper;

	private IPrimitiveTypeState m_BasePrimitiveState;

	private IBooleanState m_BoolState;

	private IIntegerState m_IntegerState;

	private IFloatState m_FloatState;

	private IVector3State m_Vector3State;

	private float m_CurrentTime = 0f;

	private const float kUpdateInterval = 0.1f;

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<DetachedBaseReplayHelper>();
		}
	}

	public override void Attached()
	{
		base.Attached();
		m_BasePrimitiveState = (IPrimitiveTypeState)base.state;
		AutoCreateSingleton<DetachedPrimitiveTypeNetworkEntityManager>.singleton.AddDetachedWeaponNetworkEntity(this);
	}

	public override void Detached()
	{
		base.Detached();
		AutoCreateSingleton<DetachedPrimitiveTypeNetworkEntityManager>.singleton.RemoveDetachedWeaponNetworkEntity(this);
	}

	public void FixedUpdateLogic()
	{
		if (primitiveTypeNetworkHelper == null && BoltNetwork.isClient)
		{
			if (m_BasePrimitiveState != null && !string.IsNullOrEmpty(m_BasePrimitiveState.FieldName))
			{
				FindNetworkHelperOnClient();
			}
		}
		else if (BoltNetwork.isServer)
		{
			m_CurrentTime += Time.fixedDeltaTime;
			if (m_CurrentTime >= 0.1f)
			{
				m_CurrentTime -= 0.1f;
				if (!string.IsNullOrEmpty(primitiveTypeNetworkHelper.fieldName) && string.IsNullOrEmpty(m_BasePrimitiveState.FieldName))
				{
					m_BasePrimitiveState.FieldName = primitiveTypeNetworkHelper.fieldName;
				}
				switch (primitiveTypeNetworkHelper.syncType)
				{
				case PrimitiveTypeNetworkHelper.OptionalTypes.Bool:
					m_BoolState.booleanValue = (bool)primitiveTypeNetworkHelper.GetValue();
					break;
				case PrimitiveTypeNetworkHelper.OptionalTypes.Float:
					m_FloatState.floatValue = (float)primitiveTypeNetworkHelper.GetValue();
					break;
				case PrimitiveTypeNetworkHelper.OptionalTypes.Int:
					m_IntegerState.integerValue = (int)primitiveTypeNetworkHelper.GetValue();
					break;
				case PrimitiveTypeNetworkHelper.OptionalTypes.Vector3:
				{
					Vector3 vector = (Vector3)primitiveTypeNetworkHelper.GetValue();
					m_Vector3State.x = vector.x;
					m_Vector3State.y = vector.y;
					m_Vector3State.z = vector.z;
					break;
				}
				}
			}
		}
		else if (BoltNetwork.isClient && !m_StopSync)
		{
			switch (primitiveTypeNetworkHelper.syncType)
			{
			case PrimitiveTypeNetworkHelper.OptionalTypes.Bool:
				primitiveTypeNetworkHelper.SetValue(m_BoolState.booleanValue);
				break;
			case PrimitiveTypeNetworkHelper.OptionalTypes.Float:
				primitiveTypeNetworkHelper.SetValue(m_FloatState.floatValue);
				break;
			case PrimitiveTypeNetworkHelper.OptionalTypes.Int:
				primitiveTypeNetworkHelper.SetValue(m_IntegerState.integerValue);
				break;
			case PrimitiveTypeNetworkHelper.OptionalTypes.Vector3:
			{
				Vector3 vector2 = new Vector3(m_Vector3State.x, m_Vector3State.y, m_Vector3State.z);
				primitiveTypeNetworkHelper.SetValue(vector2);
				break;
			}
			}
		}
	}

	protected override void OnMateFoundOnClient()
	{
		FindNetworkHelperOnClient();
	}

	private void FindNetworkHelperOnClient()
	{
		if (string.IsNullOrEmpty(m_BasePrimitiveState.FieldName) || base.mate == null)
		{
			return;
		}
		PrimitiveTypeNetworkHelper[] components = base.mate.GetComponents<PrimitiveTypeNetworkHelper>();
		foreach (PrimitiveTypeNetworkHelper primitiveTypeNetworkHelper in components)
		{
			if (primitiveTypeNetworkHelper.fieldName == m_BasePrimitiveState.FieldName)
			{
				SetNetworkHelper(primitiveTypeNetworkHelper);
				base.helper = primitiveTypeNetworkHelper;
				return;
			}
		}
		Debug.LogErrorFormat("[PrimitiveNetworkHelper] Field with name {0} can't be found on dummy {1}", ((IPrimitiveTypeState)base.state).FieldName, base.mate.name);
	}

	public void SetNetworkHelper(PrimitiveTypeNetworkHelper helper)
	{
		primitiveTypeNetworkHelper = helper;
		switch (helper.syncType)
		{
		case PrimitiveTypeNetworkHelper.OptionalTypes.Bool:
			m_BoolState = (IBooleanState)base.state;
			break;
		case PrimitiveTypeNetworkHelper.OptionalTypes.Float:
			m_FloatState = (IFloatState)base.state;
			break;
		case PrimitiveTypeNetworkHelper.OptionalTypes.Int:
			m_IntegerState = (IIntegerState)base.state;
			break;
		case PrimitiveTypeNetworkHelper.OptionalTypes.Vector3:
			m_Vector3State = (IVector3State)base.state;
			break;
		default:
			Debug.LogError("[DetachedPrimitiveTypeNetworkEntity] " + base.name + " has no state, have you attached a BoltEntity and assigned a state ?");
			break;
		}
	}
}
