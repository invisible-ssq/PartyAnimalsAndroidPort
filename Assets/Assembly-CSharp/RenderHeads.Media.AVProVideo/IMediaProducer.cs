using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

public interface IMediaProducer
{
	int GetTextureCount();

	Texture GetTexture(int index = 0);

	int GetTextureFrameCount();

	bool SupportsTextureFrameCount();

	long GetTextureTimeStamp();

	bool RequiresVerticalFlip();

	Matrix4x4 GetYpCbCrTransform();
}
