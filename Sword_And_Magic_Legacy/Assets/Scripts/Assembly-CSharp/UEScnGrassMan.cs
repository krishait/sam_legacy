using System.Collections.Generic;
using UEEngine;

public class UEScnGrassMan
{
	protected List<UEScnGrass> _LstScnAnimGrass = new List<UEScnGrass>();

	protected List<UEScnGrass> _LstScnCombineGrass = new List<UEScnGrass>();

	protected UEScnGrassCombineMan _GrassCombineMan;

	public UEScnGrassMan()
	{
		_GrassCombineMan = new UEScnGrassCombineMan();
	}

	public void Update()
	{
		_GrassCombineMan.Update();
	}

	public void OnEvent(UEScnSkillAffectedObjParam param)
	{
		_GrassCombineMan.OnEvent(param, _LstScnCombineGrass);
		AniObjOnEvent(param);
	}

	private void AniObjOnEvent(UEScnSkillAffectedObjParam param)
	{
		for (int i = 0; i < _LstScnAnimGrass.Count; i++)
		{
			_LstScnAnimGrass[i].OnEvent(param);
		}
	}

	public void Load(Dictionary<uint, UEScnObject> dic)
	{
		if (dic == null)
		{
			return;
		}
		Dictionary<uint, UEScnObject>.Enumerator enumerator = dic.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEScnGrass uEScnGrass = enumerator.Current.Value as UEScnGrass;
			if (uEScnGrass != null)
			{
				if (uEScnGrass.IsGrassType<UEScnSkillAffectedGrass>())
				{
					_LstScnCombineGrass.Add(uEScnGrass);
				}
				else if (uEScnGrass.IsGrassType<UEScnSkillAffectedPlayAniObj>())
				{
					_LstScnAnimGrass.Add(uEScnGrass);
				}
			}
		}
	}

	public void Unload()
	{
		_GrassCombineMan.UnLoad();
		_LstScnAnimGrass.Clear();
		_LstScnCombineGrass.Clear();
	}
}
