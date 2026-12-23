using UEEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UEEditorRoot : MonoBehaviour
{
	protected string SceneName = "EditorScene";

	protected string HeroName = "Model&NPC&monster&ShaMoGongJianShou&ShaMoGongJianShou.mod";

	public string MonsterName = "Model&NPC&monster&ShaMoGongJianShou&ShaMoGongJianShou.mod";

	private static UEEditorRoot _editorRoot;

	private UEActorEntity mHero;

	private UEActorEntity mTarget;

	[HideInInspector]
	private string curScene;

	[HideInInspector]
	private bool gameStarted;

	public static UEEditDisplayInfo DisplayInfo
	{
		get
		{
			if (null == _editorRoot)
			{
				return null;
			}
			return _editorRoot.gameObject.GetComponent<UEEditDisplayInfo>();
		}
	}

	public static UEEditActionDisplayInfo ActionDisplayInfo
	{
		get
		{
			if (null == _editorRoot)
			{
				return null;
			}
			return _editorRoot.gameObject.GetComponent<UEEditActionDisplayInfo>();
		}
	}

	private void Start()
	{
		if (!(null == base.gameObject))
		{
			SceneManager.sceneLoaded += OnSceneLoaded;
			if (Application.isPlaying)
			{
				Object.DontDestroyOnLoad(base.gameObject);
			}
			base.gameObject.AddComponent<AudioListener>();
			base.gameObject.AddComponent<UEEditDisplayInfo>();
			base.gameObject.AddComponent<UEEditActionDisplayInfo>();
			Init();
		}
	}

	private void Init()
	{
		_editorRoot = this;
		gameStarted = true;
		UEEngineRoot.InitRoot(RES_LOAD_TYPE.RESLOAD_FROM_RESOURCES, true);
		startGame();
	}

	public static UEActorEntity Hero()
	{
		if (null == _editorRoot)
		{
			return null;
		}
		return _editorRoot.mHero;
	}

	public static UEActorEntity Target()
	{
		if (null == _editorRoot)
		{
			return null;
		}
		return _editorRoot.mTarget;
	}

	private void startGame()
	{
		LoadScene();
		InitHero();
	}

	private void InitHero()
	{
		mHero = UEEngineRoot.Scene.AddActor(HeroName);
		mHero.OnLoadResource = onLoadHero;
		mHero.Load();
		if (UEActionCameraAnimation.HeroObj != null)
		{
			UEActionCameraAnimation.HeroObj(mHero.GameObject);
		}
		mTarget = UEEngineRoot.Scene.AddActor(MonsterName);
		mTarget.Position = new Vector3(2f, 0f, 2.5f);
		mTarget.Load();
		mTarget.Rotation = Quaternion.LookRotation(mHero.Position - mTarget.Position);
		mHero.Rotation = Quaternion.LookRotation(mTarget.Position - mHero.Position);
	}

	private void onLoadHero(UEEntityMessageParam param)
	{
		if (param.IsAllLoaded)
		{
			mHero.Position = new Vector3(0f, 0f, 0f);
		}
	}

	private void onLoadTarget()
	{
	}

	public void LoadScene()
	{
		if (Application.isPlaying && !(curScene == SceneName) && !(SceneName == string.Empty))
		{
			curScene = SceneName;
			ScnLoadParam param = new ScnLoadParam(SceneName);
			UEEngineRoot.Scene.LoadScene(param);
		}
	}

	private void OnEnterScene()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("MainCamera");
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetComponent<Camera>() != UEEngineRoot.UECamera.Camera)
			{
				UEEngineRoot.UECamera.Camera = array[i].GetComponent<Camera>();
			}
		}
	}

	private void Update()
	{
		if (gameStarted && UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.Update();
		}
	}

	private void LateUpdate()
	{
		if (gameStarted && UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.LateUpdate();
		}
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.OnDestory();
		}
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (UEEngineRoot.Root != null)
		{
			UEEngineRoot.Root.OnLevelWasLoaded();
		}
	}
}
