using UEEngine;
using UnityEngine;

public class UEMatterPickFly
{
	private const float FLY_SPEED = 12f;

	private const float TOUCH_DIST = 0.3f;

	private const float DEST_DEFAUTE_HEIGHT = 1.5f;

	private const int MAX_FLY_COUNT = 10000;

	private long mDestCID;

	private UEEffect mFlyEffect;

	private string mReachEffectPath;

	private uint mMoneyAmount;

	private UECounter mCntPickFly = new UECounter();

	private Transform mDestTransform;

	public uint MoneyAmount
	{
		get
		{
			return mMoneyAmount;
		}
		set
		{
			mMoneyAmount = value;
		}
	}

	public UEMatterPickFly(long cid, UEEffect flyeft, string reacheftpath)
	{
		mCntPickFly.period = 10000u;
		mCntPickFly.Reset();
		mDestCID = cid;
		mFlyEffect = flyeft;
		mReachEffectPath = reacheftpath;
		if (mFlyEffect != null)
		{
			mFlyEffect.Visible = true;
		}
	}

	private void UpdateDestTransform()
	{
		if (mFlyEffect != null)
		{
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			UEPlayer uEPlayer = ((playerMan == null) ? null : playerMan.GetPlayer(mDestCID));
			UEActorEntity uEActorEntity = ((uEPlayer == null) ? null : uEPlayer.GetActiveEntity(true));
			mDestTransform = ((uEActorEntity == null) ? null : uEActorEntity.GetNearestBJHangPoint(mFlyEffect.Position));
		}
	}

	public bool Tick(uint deltime)
	{
		mCntPickFly.IncCounter(deltime);
		if (mCntPickFly.IsFull() || mFlyEffect == null)
		{
			return true;
		}
		UpdateDestTransform();
		if (mDestTransform == null)
		{
			return true;
		}
		Vector3 position = mFlyEffect.Position;
		Vector3 vec = mDestTransform.position - position;
		float num = UEMathUtil.Normalize(ref vec);
		if (num <= 0.3f)
		{
			PlayReachEffect();
			return true;
		}
		float num2 = 0.001f * (float)deltime * 12f;
		if (num2 > num - 0.3f)
		{
			mFlyEffect.Position = position + (num - 0.3f) * vec;
			PlayReachEffect();
			return true;
		}
		float groundHeight = UEGlobal.GetCurWorld().GetGroundHeight(mFlyEffect.Position);
		Vector3 position2 = position + num2 * vec;
		UEMathUtil.ClampFloor(ref position2.y, groundHeight + 0.2f);
		mFlyEffect.Position = position2;
		mFlyEffect.Rotation = Quaternion.LookRotation(vec);
		return false;
	}

	public void PlayReachEffect()
	{
		if (string.IsNullOrEmpty(mReachEffectPath) || mDestTransform == null)
		{
			return;
		}
		UEPlayer player = UEGlobal.GetPlayer(mDestCID);
		UEActorEntity uEActorEntity = ((player == null) ? null : player.GetActiveEntity(true));
		if (uEActorEntity != null)
		{
			EffectParam effectParam = new EffectParam();
			effectParam.Name = mReachEffectPath;
			effectParam.BindTransform = mDestTransform;
			effectParam.CanRelease = true;
			effectParam.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			UEGlobal.AddEntityEffect(uEActorEntity, effectParam);
			if (MoneyAmount != 0 && player.IsHostPlayer())
			{
				string content = string.Format(UEGlobal.GetString("PICK_MONEY"), MoneyAmount.ToString());
				player.AddBubbleText(UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_GAIN_MONEY, content, -2L);
			}
		}
	}

	public void Release()
	{
		if (mFlyEffect != null)
		{
			UEScene.RemoveSceneEffect(mFlyEffect);
			mFlyEffect = null;
		}
	}
}
