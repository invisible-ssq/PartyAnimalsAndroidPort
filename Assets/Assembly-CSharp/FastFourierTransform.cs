using UnityEngine;

public class FastFourierTransform
{
	private const int LOCAL_WORK_GROUPS_X = 8;

	private const int LOCAL_WORK_GROUPS_Y = 8;

	private readonly int size;

	private readonly ComputeShader fftShader;

	private readonly RenderTexture precomputedData;

	private readonly int KERNEL_PRECOMPUTE;

	private readonly int KERNEL_HORIZONTAL_STEP_FFT;

	private readonly int KERNEL_VERTICAL_STEP_FFT;

	private readonly int KERNEL_HORIZONTAL_STEP_IFFT;

	private readonly int KERNEL_VERTICAL_STEP_IFFT;

	private readonly int KERNEL_SCALE;

	private readonly int KERNEL_PERMUTE;

	private readonly int PROP_ID_PRECOMPUTE_BUFFER = Shader.PropertyToID("PrecomputeBuffer");

	private readonly int PROP_ID_PRECOMPUTED_DATA = Shader.PropertyToID("PrecomputedData");

	private readonly int PROP_ID_BUFFER0 = Shader.PropertyToID("Buffer0");

	private readonly int PROP_ID_BUFFER1 = Shader.PropertyToID("Buffer1");

	private readonly int PROP_ID_SIZE = Shader.PropertyToID("Size");

	private readonly int PROP_ID_STEP = Shader.PropertyToID("Step");

	private readonly int PROP_ID_PINGPONG = Shader.PropertyToID("PingPong");

	public static RenderTexture CreateRenderTexture(int size, RenderTextureFormat format = RenderTextureFormat.RGFloat, bool useMips = false)
	{
		RenderTexture renderTexture = new RenderTexture(size, size, 0, format, RenderTextureReadWrite.Linear);
		renderTexture.useMipMap = useMips;
		renderTexture.autoGenerateMips = false;
		renderTexture.anisoLevel = 6;
		renderTexture.filterMode = FilterMode.Trilinear;
		renderTexture.wrapMode = TextureWrapMode.Repeat;
		renderTexture.enableRandomWrite = true;
		renderTexture.Create();
		return renderTexture;
	}

	public FastFourierTransform(int size, ComputeShader fftShader)
	{
		this.size = size;
		this.fftShader = fftShader;
		precomputedData = PrecomputeTwiddleFactorsAndInputIndices();
		KERNEL_PRECOMPUTE = fftShader.FindKernel("PrecomputeTwiddleFactorsAndInputIndices");
		KERNEL_HORIZONTAL_STEP_FFT = fftShader.FindKernel("HorizontalStepFFT");
		KERNEL_VERTICAL_STEP_FFT = fftShader.FindKernel("VerticalStepFFT");
		KERNEL_HORIZONTAL_STEP_IFFT = fftShader.FindKernel("HorizontalStepInverseFFT");
		KERNEL_VERTICAL_STEP_IFFT = fftShader.FindKernel("VerticalStepInverseFFT");
		KERNEL_SCALE = fftShader.FindKernel("Scale");
		KERNEL_PERMUTE = fftShader.FindKernel("Permute");
	}

	public void FFT2D(RenderTexture input, RenderTexture buffer, bool outputToInput = false)
	{
		int num = (int)Mathf.Log(size, 2f);
		bool flag = false;
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_FFT, PROP_ID_PRECOMPUTED_DATA, precomputedData);
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_FFT, PROP_ID_BUFFER0, input);
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_FFT, PROP_ID_BUFFER1, buffer);
		for (int i = 0; i < num; i++)
		{
			flag = !flag;
			fftShader.SetInt(PROP_ID_STEP, i);
			fftShader.SetBool(PROP_ID_PINGPONG, flag);
			fftShader.Dispatch(KERNEL_HORIZONTAL_STEP_FFT, size / 8, size / 8, 1);
		}
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_FFT, PROP_ID_PRECOMPUTED_DATA, precomputedData);
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_FFT, PROP_ID_BUFFER0, input);
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_FFT, PROP_ID_BUFFER1, buffer);
		for (int j = 0; j < num; j++)
		{
			flag = !flag;
			fftShader.SetInt(PROP_ID_STEP, j);
			fftShader.SetBool(PROP_ID_PINGPONG, flag);
			fftShader.Dispatch(KERNEL_VERTICAL_STEP_FFT, size / 8, size / 8, 1);
		}
		if (flag && outputToInput)
		{
			Graphics.Blit(buffer, input);
		}
		if (!flag && !outputToInput)
		{
			Graphics.Blit(input, buffer);
		}
	}

	public void IFFT2D(RenderTexture input, RenderTexture buffer, bool outputToInput = false, bool scale = true, bool permute = false)
	{
		int num = (int)Mathf.Log(size, 2f);
		bool flag = false;
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_IFFT, PROP_ID_PRECOMPUTED_DATA, precomputedData);
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_IFFT, PROP_ID_BUFFER0, input);
		fftShader.SetTexture(KERNEL_HORIZONTAL_STEP_IFFT, PROP_ID_BUFFER1, buffer);
		for (int i = 0; i < num; i++)
		{
			flag = !flag;
			fftShader.SetInt(PROP_ID_STEP, i);
			fftShader.SetBool(PROP_ID_PINGPONG, flag);
			fftShader.Dispatch(KERNEL_HORIZONTAL_STEP_IFFT, size / 8, size / 8, 1);
		}
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_IFFT, PROP_ID_PRECOMPUTED_DATA, precomputedData);
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_IFFT, PROP_ID_BUFFER0, input);
		fftShader.SetTexture(KERNEL_VERTICAL_STEP_IFFT, PROP_ID_BUFFER1, buffer);
		for (int j = 0; j < num; j++)
		{
			flag = !flag;
			fftShader.SetInt(PROP_ID_STEP, j);
			fftShader.SetBool(PROP_ID_PINGPONG, flag);
			fftShader.Dispatch(KERNEL_VERTICAL_STEP_IFFT, size / 8, size / 8, 1);
		}
		if (flag && outputToInput)
		{
			Graphics.Blit(buffer, input);
		}
		if (!flag && !outputToInput)
		{
			Graphics.Blit(input, buffer);
		}
		if (permute)
		{
			fftShader.SetInt(PROP_ID_SIZE, size);
			fftShader.SetTexture(KERNEL_PERMUTE, PROP_ID_BUFFER0, outputToInput ? input : buffer);
			fftShader.Dispatch(KERNEL_PERMUTE, size / 8, size / 8, 1);
		}
		if (scale)
		{
			fftShader.SetInt(PROP_ID_SIZE, size);
			fftShader.SetTexture(KERNEL_SCALE, PROP_ID_BUFFER0, outputToInput ? input : buffer);
			fftShader.Dispatch(KERNEL_SCALE, size / 8, size / 8, 1);
		}
	}

	private RenderTexture PrecomputeTwiddleFactorsAndInputIndices()
	{
		int num = (int)Mathf.Log(size, 2f);
		RenderTexture renderTexture = new RenderTexture(num, size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		renderTexture.filterMode = FilterMode.Point;
		renderTexture.wrapMode = TextureWrapMode.Repeat;
		renderTexture.enableRandomWrite = true;
		renderTexture.Create();
		fftShader.SetInt(PROP_ID_SIZE, size);
		fftShader.SetTexture(KERNEL_PRECOMPUTE, PROP_ID_PRECOMPUTE_BUFFER, renderTexture);
		fftShader.Dispatch(KERNEL_PRECOMPUTE, num, size / 2 / 8, 1);
		return renderTexture;
	}
}
