using System.Collections;
using System.Collections.Generic;
using System.Resources;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Managers : MonoBehaviour
{
    private static Managers s_instance;
    private CharacterManager _character = new CharacterManager();
    private CustomerManager _customer = new CustomerManager();
    private DataManager _data = new DataManager();
    private EventManager _event = new EventManager();
    private InputManager _input = new InputManager();
    private ItemManager _item = new ItemManager();
    private PathManager _path = new PathManager();
    private PlayDataManager _playData = new PlayDataManager();
    private PoolManager _pool = new PoolManager();
    private ProbManager _prob = new ProbManager();
    private ResourceManager _resource = new ResourceManager();
    private SequenceManager _sequence = new SequenceManager();
    private SceneManagerEx _scene = new SceneManagerEx();
    private SoundManager _sound = new SoundManager();
    private TileManager _tile = new TileManager();
    private UIManager _ui = new UIManager();
    private UpgradeManager _upgrade = new UpgradeManager();
    private EmployeeManager _employee = new EmployeeManager();
    private WorkManager _work = new WorkManager();
    private WorkMediator _workMediator = new WorkMediator();
    private WorldEventManager _worldEvent = new WorldEventManager();
    
    private static Managers Instance { get { Init(); return s_instance; } }
    public static CharacterManager Character { get { return Instance._character; } }
    public static CustomerManager Customer { get { return Instance._customer; } }
    public static DataManager Data { get { return Instance._data; } }
    public static EventManager Event { get { return Instance._event; } }
    public static InputManager Input { get { return Instance._input; } }
    public static ItemManager Item { get { return Instance._item; } }
    public static PathManager Path { get { return Instance._path; } }
    public static PlayDataManager PlayData { get { return Instance._playData; } }
    public static PoolManager Pool { get { return Instance._pool; } }
    public static ProbManager Prob { get { return Instance._prob; } }
    public static ResourceManager Resource { get { return Instance._resource; } }
    public static SequenceManager Sequence { get { return Instance._sequence; } }
    public static SceneManagerEx Scene { get { return Instance._scene; } }
    public static SoundManager Sound { get { return Instance._sound; } } 
    public static TileManager Tile { get { return Instance._tile; } }
    public static UIManager UI { get { return Instance._ui; } }
    public static UpgradeManager Upgrade { get { return Instance._upgrade; } }
    public static EmployeeManager Employee { get { return Instance._employee; } }
    public static WorkManager Work { get { return Instance._work; } }
    private WorkMediator WorkMediator { get { return Instance._workMediator; } }
    private static WorldEventManager WorldEvent { get { return Instance._worldEvent; } }


    private void Awake()
    {
        Application.targetFrameRate = 120;
    }
    void Start()
    {
        Init();
    }

    void Update()
    {
        Input.OnUpdate();
        Path.OnUpdate();
        WorkMediator.OnUpdate();
        Event.OnUpdate();
        WorldEvent.OnUpdate();
    }

    public static void OnSceneChanged()
    {
    }

    static void Init()
    {
        if (null == s_instance)
        {
            GameObject gameobject = GameObject.Find("@Managers");
            if (null == gameobject)
            {
                gameobject = new GameObject { name = "@Managers" };
                gameobject.AddComponent<Managers>();
            }

            DontDestroyOnLoad(gameobject);
            s_instance = gameobject.GetComponent<Managers>();

            /* 자식 매너지 초기화  */
            s_instance.InitChilds();
            /* End */
        }
    }

    private void InitChilds()
    {
        Tile.Init(new Vector2Int(100, 100));
        Sound.Init();
        Pool.Init();
        PlayData.Init();
        Data.Init();
        Event.Init();
        Input.Init();
        Item.Init();
        WorkMediator.Init();
        WorldEvent.Init();
        Sequence.Init();
        Prob.Init();
        Customer.Init();
        Character.Init();
    }

    static public void Clear()
    {
        Sound.Clear();
        Sequence.Clear();
        Input.Clear();
        Item.Clear();
        Event.Clear();
        Scene.Clear();
        UI.Clear();
        Pool.Clear();
        Prob.Clear();
        Customer.Clear();
    }
}
