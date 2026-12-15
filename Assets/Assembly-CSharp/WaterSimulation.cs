using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WaterSimulation : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IDragHandler
{
	public int waterSimRate = 60;

	private float t;

	public CustomRenderTexture water_rt;

	public float dropRadius = 1f;

	public bool pause = false;

	public int initialDropCount = 20;

	private CustomRenderTextureUpdateZone[] zones = null;

	private Collider collider;

	private CustomRenderTextureUpdateZone defaultZone;

	private CustomRenderTextureUpdateZone normalZone;

	private CustomRenderTextureUpdateZone waveZone;

	private void Start()
	{
		water_rt.Initialize();
		collider = GetComponent<Collider>();
		defaultZone = default(CustomRenderTextureUpdateZone);
		defaultZone.needSwap = true;
		defaultZone.passIndex = 0;
		defaultZone.rotation = 0f;
		defaultZone.updateZoneCenter = new Vector2(0.5f, 0.5f);
		defaultZone.updateZoneSize = new Vector2(1f, 1f);
		normalZone = default(CustomRenderTextureUpdateZone);
		normalZone.needSwap = true;
		normalZone.passIndex = 2;
		normalZone.rotation = 0f;
		normalZone.updateZoneCenter = new Vector2(0.5f, 0.5f);
		normalZone.updateZoneSize = new Vector2(1f, 1f);
		waveZone = default(CustomRenderTextureUpdateZone);
		waveZone.needSwap = true;
		waveZone.passIndex = 1;
		waveZone.rotation = 0f;
		waveZone.updateZoneSize = new Vector2(dropRadius, dropRadius);
		List<CustomRenderTextureUpdateZone> list = new List<CustomRenderTextureUpdateZone>();
		for (int i = 0; i < initialDropCount; i++)
		{
			waveZone.updateZoneCenter = new Vector2(Random.Range(0f, 1f), Random.Range(0f, 1f));
			list.Add(waveZone);
		}
		zones = list.ToArray();
	}

	public void OnDrag(PointerEventData ped)
	{
		AddWave(ped);
	}

	public void OnPointerClick(PointerEventData ped)
	{
		AddWave(ped);
	}

	private void AddWave(PointerEventData ped)
	{
		RectTransform component = GetComponent<RectTransform>();
		if (!(component == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(component, ped.position, ped.pressEventCamera, out var localPoint))
		{
			Vector2 uv = Rect.PointToNormalized(component.rect, localPoint);
			bool flag = ped.button == PointerEventData.InputButton.Left;
			AddWave(uv);
		}
	}

	private void AddWave(Vector2 uv)
	{
		waveZone.updateZoneCenter = new Vector2(uv.x, 1f - uv.y);
		if (pause)
		{
			zones = new CustomRenderTextureUpdateZone[2] { waveZone, normalZone };
		}
		else
		{
			zones = new CustomRenderTextureUpdateZone[4] { defaultZone, defaultZone, waveZone, normalZone };
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			pause = !pause;
		}
		t += Time.deltaTime;
		if (t >= 1f / (float)waterSimRate)
		{
			UpdateZones();
			if (zones != null)
			{
				water_rt.SetUpdateZones(zones);
				zones = null;
				if (pause)
				{
					water_rt.Update(1);
				}
			}
			else
			{
				water_rt.SetUpdateZones(new CustomRenderTextureUpdateZone[3] { defaultZone, defaultZone, normalZone });
			}
			if (!pause)
			{
				water_rt.Update(1);
			}
			t = 0f;
		}
		if (Input.GetKey(KeyCode.N))
		{
			water_rt.Update(1);
		}
	}

	private void UpdateZones()
	{
		if (collider == null)
		{
			return;
		}
		bool mouseButtonDown = Input.GetMouseButtonDown(0);
		bool mouseButtonDown2 = Input.GetMouseButtonDown(1);
		if (mouseButtonDown || mouseButtonDown2)
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (collider.Raycast(ray, out var hitInfo, 100f))
			{
				AddWave(hitInfo.textureCoord2);
			}
		}
	}
}
