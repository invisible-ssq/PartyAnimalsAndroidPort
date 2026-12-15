using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace LEO_PROTOTYPE;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class FullScreenRenderer : MonoBehaviour
{
	private static Mesh fullScreenTriangle;

	public CameraEvent injectPoint = CameraEvent.AfterEverything;

	private Camera m_Camera;

	private CameraEvent m_CurrentInjected;

	public Material material;

	private CommandBuffer m_FullScreenTriangleCMD;

	public Texture2D noiseTex;

	public Cubemap envirTex;

	[Range(0f, 10f)]
	public float exposure = 1f;

	private static void InitializeStatic()
	{
		if (!fullScreenTriangle)
		{
			Mesh mesh = new Mesh();
			mesh.name = "My Post-Processing Stack Full-Screen Triangle";
			mesh.vertices = new Vector3[3]
			{
				new Vector3(-1f, -1f, 0f),
				new Vector3(-1f, 3f, 0f),
				new Vector3(3f, -1f, 0f)
			};
			mesh.triangles = new int[3] { 0, 1, 2 };
			fullScreenTriangle = mesh;
			fullScreenTriangle.UploadMeshData(markNoLongerReadable: true);
		}
	}

	private static void UninitializeStatic()
	{
		if (fullScreenTriangle != null)
		{
			Object.DestroyImmediate(fullScreenTriangle);
		}
	}

	private void Awake()
	{
		InitializeStatic();
	}

	private void OnEnable()
	{
		m_CurrentInjected = injectPoint;
		m_Camera = GetComponent<Camera>();
		m_FullScreenTriangleCMD = new CommandBuffer();
		m_FullScreenTriangleCMD.name = "Custom_FullScreenTriangle";
		if (fullScreenTriangle == null)
		{
			InitializeStatic();
		}
		UpdateCommand();
		m_Camera.AddCommandBuffer(m_CurrentInjected, m_FullScreenTriangleCMD);
	}

	private void OnDisable()
	{
		m_Camera.RemoveCommandBuffer(m_CurrentInjected, m_FullScreenTriangleCMD);
	}

	private void OnDestroy()
	{
		UninitializeStatic();
	}

	private void OnPreRender()
	{
		if (m_CurrentInjected != injectPoint)
		{
			OnDisable();
			OnEnable();
		}
		if (m_FullScreenTriangleCMD != null)
		{
			UpdateCommand();
		}
	}

	private void UpdateCommand()
	{
		m_FullScreenTriangleCMD.Clear();
		int num = Shader.PropertyToID("_ScreenColor");
		m_FullScreenTriangleCMD.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, GraphicsFormat.R32G32B32A32_SFloat);
		m_FullScreenTriangleCMD.Blit(BuiltinRenderTextureType.CameraTarget, num);
		m_FullScreenTriangleCMD.SetGlobalTexture("_ScreenColor", num);
		m_FullScreenTriangleCMD.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
		m_FullScreenTriangleCMD.DrawMesh(fullScreenTriangle, Matrix4x4.identity, material);
		m_FullScreenTriangleCMD.SetGlobalTexture("_NoiseTexture", noiseTex);
		m_FullScreenTriangleCMD.SetGlobalTexture("_EnvirTex", envirTex);
		m_FullScreenTriangleCMD.SetGlobalFloat("_EnvirExposure", Mathf.Pow(2f, exposure));
		m_FullScreenTriangleCMD.ReleaseTemporaryRT(num);
	}
}
