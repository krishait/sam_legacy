using UnityEngine;

public class UEHomeFurniturePlane
{
	private GameObject m_object;

	public ulong m_mark;

	public Material m_material;

	public Texture2D m_tMark;

	private Color[] m_colors = new Color[64];

	private Transform parent;

	public UEHomeFurniturePlane(Transform ObjTransform, ulong mask)
	{
		parent = ObjTransform;
		m_mark = mask;
	}

	public void CreateMesh(float cellLength)
	{
		if (m_object != null)
		{
			Object.DestroyImmediate(m_object);
			m_object = null;
		}
		m_object = new GameObject();
		m_object.name = parent.name + "_plane";
		m_object.transform.parent = parent.transform;
		m_object.transform.localPosition = new Vector3(0.25f, 0f, 0.25f);
		m_object.transform.localEulerAngles = Vector3.zero;
		m_object.transform.localScale = new Vector3(1.1428572f, 1.1428572f, 1.1428572f);
		float num = 7f * cellLength * 0.5f;
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(0f - num, 0f, 0f - num),
			new Vector3(num, 0f, 0f - num),
			new Vector3(num, 0f, num),
			new Vector3(0f - num, 0f, num)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		int[] triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.uv = uv;
		MeshRenderer meshRenderer = m_object.AddComponent<MeshRenderer>();
		m_object.AddComponent<MeshFilter>().mesh = mesh;
		if (meshRenderer.sharedMaterial == null)
		{
			Material material = (meshRenderer.sharedMaterial = new Material(Shader.Find("UE/Furniture/Plane")));
			m_material = material;
			m_tMark = new Texture2D(8, 8);
			m_material.SetTexture("_mark", m_tMark);
		}
		BuildMark();
	}

	public void Show()
	{
		if (m_object != null)
		{
			m_object.SetActive(true);
		}
	}

	public void Hide()
	{
		if (m_object != null)
		{
			m_object.SetActive(false);
		}
	}

	public void Destroy()
	{
		if (m_object != null)
		{
			Object.Destroy(m_object);
			m_object = null;
		}
	}

	public void BuildMark()
	{
		for (int i = 0; i < 49; i++)
		{
			int num = i % 7;
			int num2 = i / 7;
			int num3 = num2 * 8 + num;
			if ((m_mark & (ulong)(1L << i)) != 0)
			{
				m_colors[num3] = new Color(1f, 0f, 0f);
			}
			else
			{
				m_colors[num3] = new Color(0f, 0f, 0f);
			}
		}
		m_tMark.SetPixels(m_colors);
		m_tMark.Apply();
		m_material.SetTexture("_mark", m_tMark);
	}

	public void SetColor(bool isLegal)
	{
		m_material.SetFloat("_isLegal", (!isLegal) ? (-1f) : 1f);
	}
}
