using UnityEngine;

namespace UEEngine
{
	public class UEPoolEffectRes : UEPoolResInfo
	{
		public UEEffect Effect
		{
			get
			{
				if (ResObj == null)
				{
					return null;
				}
				return ResObj as UEEffect;
			}
		}

		public override bool ReleaseRes()
		{
			if (base.ReleaseRes())
			{
				if (Effect != null)
				{
					if (Effect.GameObject == null)
					{
						Status = PoolObjStatus.DEL;
						UELogMan.LogMsg("release effect error: gameobject is null!" + Effect.PathName);
					}
					else
					{
						Transform parent = ((!(null == UEEngineRoot.EffectMan.PoolManObj)) ? UEEngineRoot.EffectMan.PoolManObj.transform : null);
						Effect.Reset(parent);
					}
				}
				return true;
			}
			return false;
		}

		public override void Release()
		{
			UEEffect uEEffect = ResObj as UEEffect;
			if (uEEffect != null)
			{
				if (Status == PoolObjStatus.BUSY)
				{
					UELogMan.LogMsg("release effect error: " + uEEffect.PathName);
				}
				else
				{
					uEEffect.Destroy();
				}
			}
			base.Release();
		}

		public override void Update()
		{
			base.Update();
			UEEffect effect = Effect;
			if (effect != null && Status != PoolObjStatus.DEL && effect.Visible)
			{
				effect.Update();
			}
		}
	}
}
