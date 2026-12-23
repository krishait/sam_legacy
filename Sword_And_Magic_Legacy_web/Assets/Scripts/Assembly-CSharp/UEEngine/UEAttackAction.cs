using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEAttackAction
	{
		public const string Format_Version = "Version: ";

		public const string Format_CompCount = "CompCount: ";

		public const string Format_LifeTime = "LifeTime: ";

		public const string Format_ActionName = "ActionName: ";

		protected uint mVersion;

		protected List<UEAttackActionComponent> mListComponent = new List<UEAttackActionComponent>();

		protected float mLifeTime = 3f;

		protected bool mEnable = true;

		protected float mLocalTime;

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public ATTACK_ACTION_PLAY_STATE PlayState { get; set; }

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public UEAttackActionParam Param { get; set; }

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public float LocalTime
		{
			get
			{
				return mLocalTime;
			}
			set
			{
				mLocalTime = value;
			}
		}

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEAttackActionComponent> ListComponent
		{
			get
			{
				return mListComponent;
			}
			set
			{
				mListComponent = value;
			}
		}

		public UEAttackAction(UEAttackActionParam param)
		{
			Param = param;
			PlayState = ATTACK_ACTION_PLAY_STATE.INIT_ACTION;
		}

		public void OnDestroy()
		{
			Stop();
			mLocalTime = 0f;
		}

		public void Update()
		{
			if (PlayState == ATTACK_ACTION_PLAY_STATE.FINISHED)
			{
				return;
			}
			if (PlayState == ATTACK_ACTION_PLAY_STATE.INIT_ACTION)
			{
				Play();
				return;
			}
			if (PlayState == ATTACK_ACTION_PLAY_STATE.LOADED_DATA)
			{
				BeginAction();
				return;
			}
			mLocalTime = UEEngineRoot.RealTime.DeltaTime + mLocalTime;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].Update();
			}
		}

		public void Replay()
		{
			if (UEEngineRoot.IsEditor)
			{
				ResetCompData();
				PlayState = ATTACK_ACTION_PLAY_STATE.LOADED_DATA;
				LocalTime = 0f;
				BeginAction();
			}
		}

		public void AddComponent(UEAttackActionComponent comp)
		{
			comp.AttackAction = this;
			comp.FinishCallback = OnFlyFinished;
			ListComponent.Add(comp);
		}

		public UEAttackActionComponent GetComponent(int nIndex)
		{
			return ListComponent[nIndex];
		}

		public T[] GetComponent<T>() where T : UEAttackActionComponent
		{
			List<T> list = new List<T>();
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEAttackActionComponent uEAttackActionComponent = ListComponent[i];
				T val = uEAttackActionComponent as T;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list.ToArray();
		}

		public int GetComponentCount()
		{
			return ListComponent.Count;
		}

		public void DelComponent(int nIndex)
		{
			ListComponent.RemoveAt(nIndex);
		}

		public bool IsStop()
		{
			return PlayState == ATTACK_ACTION_PLAY_STATE.FINISHED;
		}

		public bool BeginAction<T>() where T : UEAttackActionComponent
		{
			bool result = false;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEAttackActionComponent uEAttackActionComponent = ListComponent[i];
				if (uEAttackActionComponent as T != null)
				{
					uEAttackActionComponent.BeginAction();
					result = true;
				}
			}
			return result;
		}

		internal void EnableAttackAction<T>(bool bEnable) where T : UEAttackActionComponent
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEAttackActionComponent uEAttackActionComponent = ListComponent[i];
				if (uEAttackActionComponent as T != null)
				{
					uEAttackActionComponent.Enable = bEnable;
				}
			}
		}

		internal bool IsAllAttackActionFinished()
		{
			bool result = true;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				UEAttackActionComponent uEAttackActionComponent = ListComponent[i];
				if (uEAttackActionComponent.TriggerType != AttackActionTriggerType.Finish)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		internal bool CanPlayCachedAction()
		{
			return PlayState == ATTACK_ACTION_PLAY_STATE.LOADED_DATA;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			fs.Writer.Write(3u);
			int count = mListComponent.Count;
			fs.Writer.Write(count);
			bool flag = true;
			for (int i = 0; i < count; i++)
			{
				fs.Writer.Write((int)mListComponent[i].AttackType);
				flag &= mListComponent[i].Save(fs);
			}
			return flag;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			mVersion = fs.Reader.ReadUInt32();
			ListComponent.Clear();
			int num = fs.Reader.ReadInt32();
			bool flag = true;
			for (int i = 0; i < num; i++)
			{
				UEAttackActionType type = (UEAttackActionType)fs.Reader.ReadInt32();
				UEAttackActionComponent uEAttackActionComponent = UEAttackActionComponent.CreateAttackActionComp(type);
				if (uEAttackActionComponent != null)
				{
					uEAttackActionComponent.Owner = this;
					flag &= uEAttackActionComponent.Load(fs, mVersion);
					ListComponent.Add(uEAttackActionComponent);
				}
			}
			return flag;
		}

		public bool SaveData(string name)
		{
			string pathByName = UEEngineFileUtil.GetPathByName(name, true);
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenWrite(pathByName))
			{
				uEBinaryFile.Close();
				return false;
			}
			Save(uEBinaryFile);
			uEBinaryFile.Close();
			return true;
		}

		public bool CloneData(UEAttackAction att)
		{
			mVersion = att.mVersion;
			ListComponent.Clear();
			bool flag = true;
			for (int i = 0; i < att.ListComponent.Count; i++)
			{
				UEAttackActionType attackType = att.ListComponent[i].AttackType;
				UEAttackActionComponent uEAttackActionComponent = UEAttackActionComponent.CreateAttackActionComp(attackType);
				if (uEAttackActionComponent != null)
				{
					uEAttackActionComponent.Owner = this;
					flag &= uEAttackActionComponent.CloneData(att.ListComponent[i]);
					ListComponent.Add(uEAttackActionComponent);
				}
			}
			return flag;
		}

		public bool LoadData(byte[] data)
		{
			UEBinaryFile uEBinaryFile = new UEBinaryFile(Encoding.Unicode);
			if (!uEBinaryFile.OpenRead(data))
			{
				uEBinaryFile.Close();
				return false;
			}
			if (!Load(uEBinaryFile, 3u))
			{
				uEBinaryFile.Close();
				return false;
			}
			uEBinaryFile.Close();
			return true;
		}

		public void ResetCompData()
		{
			DestroyActComponent(true);
			mLocalTime = 0f;
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].AttackAction = this;
				UEAttackActionComponent uEAttackActionComponent = ListComponent[i];
				uEAttackActionComponent.FinishCallback = (Action<UEAttackActionComponent>)Delegate.Combine(uEAttackActionComponent.FinishCallback, new Action<UEAttackActionComponent>(OnFlyFinished));
			}
		}

		private void PreLoadCompData()
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].PreLoad();
			}
		}

		public void PreLoadData()
		{
			PlayState = ATTACK_ACTION_PLAY_STATE.PRECACHE_DATA;
			UEEngineRoot.ResMgrImp.GetAsset(Param.AttName, OnLoadData, Param.Priority, Param.StayType);
		}

		public void Play()
		{
			PlayState = ATTACK_ACTION_PLAY_STATE.LOADING_DATA;
			UEEngineRoot.ResMgrImp.GetAsset(Param.AttName, OnLoadData, Param.Priority, Param.StayType);
		}

		private void OnLoadData(string name, object obj)
		{
			if (obj == null)
			{
				OnDestroy();
				return;
			}
			UEEngineRoot.ResMgr.ReleaseAsset(name);
			if (obj.GetType() == typeof(UEAttackAction))
			{
				if (!CloneData(obj as UEAttackAction))
				{
					OnDestroy();
					return;
				}
			}
			else if (!LoadDataFromBytes(name, obj as UnityEngine.Object))
			{
				return;
			}
			ResetCompData();
			if (PlayState == ATTACK_ACTION_PLAY_STATE.LOADING_DATA)
			{
				PlayState = ATTACK_ACTION_PLAY_STATE.LOADED_DATA;
				BeginAction();
			}
			else
			{
				PlayState = ATTACK_ACTION_PLAY_STATE.LOADED_DATA;
				PreLoadCompData();
			}
		}

		internal bool LoadDataFromBytes(string name, UnityEngine.Object databytes)
		{
			TextAsset textAsset = databytes as TextAsset;
			if (null == textAsset)
			{
				UELogMan.LogError("load att data error: obj == null " + name);
				OnDestroy();
				return false;
			}
			byte[] bytes = textAsset.bytes;
			if (bytes == null)
			{
				UELogMan.LogError("load att data error: tasset.bytes == null " + name);
				OnDestroy();
				return false;
			}
			if (!LoadData(bytes))
			{
				UELogMan.LogError("load att loaddata error: " + name);
				OnDestroy();
				return false;
			}
			return true;
		}

		public void BeginAction()
		{
			if (PlayState == ATTACK_ACTION_PLAY_STATE.LOADED_DATA)
			{
				PlayState = ATTACK_ACTION_PLAY_STATE.PLAYING;
				if (!BeginAction<UEAttackFlyComponent>())
				{
					BeginAction<UEAttackHitComponent>();
				}
				BeginAction<UEAttackIronChainComponent>();
			}
		}

		public bool HasMissing()
		{
			bool result = false;
			for (int i = 0; i < mListComponent.Count; i++)
			{
				if (mListComponent[i].HasMissing())
				{
					result = true;
					break;
				}
			}
			return result;
		}

		private void DestroyActComponent(bool onlyDestory = false)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].OnDestroy();
			}
			if (!onlyDestory)
			{
				ListComponent.Clear();
			}
		}

		private void OnFlyFinished(UEAttackActionComponent comp)
		{
			if (comp.GetType() == typeof(UEAttackFlyComponent))
			{
				BeginAction<UEAttackHitComponent>();
				BeginAction<UEAttackFlyBackComponent>();
			}
			else if (IsAllAttackActionFinished())
			{
				PlayState = ATTACK_ACTION_PLAY_STATE.FINISHED;
			}
		}

		internal void GetRes(HashSet<string> setRes)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].GetRes(setRes);
			}
		}

		internal void GetResAsset(HashSet<string> setRes)
		{
			for (int i = 0; i < ListComponent.Count; i++)
			{
				ListComponent[i].GetResAsset(setRes);
			}
		}

		public void Stop()
		{
			PlayState = ATTACK_ACTION_PLAY_STATE.FINISHED;
			DestroyActComponent(true);
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(Param.AttName, OnLoadData);
			UEEngineRoot.ResMgrImp.ReleaseAsset(Param.AttName);
		}

		public UEEntity GetEmitterEntity()
		{
			return UEEngineRoot.Scene.GetEntityByID(Param.CastEntityID);
		}

		public UEEntity GetTargetEntity()
		{
			return UEEngineRoot.Scene.GetEntityByID(Param.TargetEntityID);
		}
	}
}
