using UnityEngine;

public class UEScnSkillAffectedGrass : UEScnSkillAffectedObjBase
{
	private Mesh _ownMesh;

	private Material _sharedMaterial;

	private void Awake()
	{
		_ownMesh = base.gameObject.GetComponent<MeshFilter>().sharedMesh;
	}

	public override void Start()
	{
		_sharedMaterial = GetComponent<Renderer>().sharedMaterial;
		_sharedMaterial.SetFloat("_power", 0f);
	}

	public override void OnDestroy()
	{
	}

	public Mesh GetMesh()
	{
		return _ownMesh;
	}

	public override Material GetMaterial()
	{
		return _sharedMaterial;
	}
}
