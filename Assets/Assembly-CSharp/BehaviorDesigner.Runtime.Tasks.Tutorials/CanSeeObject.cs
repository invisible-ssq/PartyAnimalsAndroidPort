using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Tutorials;

[TaskCategory("Tutorial")]
[TaskIcon("Assets/Behavior Designer Tutorials/Tasks/Editor/{SkinColor}CanSeeObjectIcon.png")]
public class CanSeeObject : Conditional
{
	[Tooltip("The object that we are searching for")]
	public SharedGameObject targetObject;

	[Tooltip("The field of view angle of the agent (in degrees)")]
	public SharedFloat fieldOfViewAngle = 90f;

	[Tooltip("The distance that the agent can see")]
	public SharedFloat viewDistance = 1000f;

	[Tooltip("The object that is within sight")]
	public SharedGameObject returnedObject;

	public override TaskStatus OnUpdate()
	{
		returnedObject.Value = WithinSight(targetObject.Value, fieldOfViewAngle.Value, viewDistance.Value);
		if (returnedObject.Value != null)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	private GameObject WithinSight(GameObject targetObject, float fieldOfViewAngle, float viewDistance)
	{
		if (targetObject == null)
		{
			return null;
		}
		Vector3 from = targetObject.transform.position - transform.position;
		from.y = 0f;
		float num = Vector3.Angle(from, transform.forward);
		if (from.magnitude < viewDistance && num < fieldOfViewAngle * 0.5f && LineOfSight(targetObject))
		{
			return targetObject;
		}
		return null;
	}

	private bool LineOfSight(GameObject targetObject)
	{
		if (Physics.Linecast(transform.position, targetObject.transform.position, out var hitInfo) && (hitInfo.transform.IsChildOf(targetObject.transform) || targetObject.transform.IsChildOf(hitInfo.transform)))
		{
			return true;
		}
		return false;
	}

	public override void OnDrawGizmos()
	{
	}
}
