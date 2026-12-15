using System;
using System.Collections.Generic;

namespace RayFire;

[Serializable]
public class RFSound
{
	public float multiplier = 1f;

	public bool cameraCheck = true;

	public bool playOnCollision = false;

	public List<RFCollisionAudio> collisions;

	public bool playOnDemolition = true;

	public List<RFDemolitionAudio> demolition;

	public float minSize;

	public float minDistanceToCamera;
}
