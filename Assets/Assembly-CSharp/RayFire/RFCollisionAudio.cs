using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFCollisionAudio
{
	public bool byMaterial = false;

	public MaterialType collisionMaterial;

	public float collisionStrength;

	public float volume;

	public float range;

	public AudioClip clip;
}
