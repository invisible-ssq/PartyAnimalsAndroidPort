using System;
using UnityEngine;

namespace VertPaint;

public class ShaderPrepEventArgs : EventArgs
{
	public Texture2D RepackedTexture { get; private set; }

	public byte[] RepackedTextureBytes { get; private set; }

	public string FilePath { get; private set; }

	public ShaderPrepEventArgs(Texture2D repackedTexture, byte[] repackedTextureBytes, string filePath)
	{
		RepackedTexture = repackedTexture;
		RepackedTextureBytes = repackedTextureBytes;
		FilePath = filePath;
	}
}
