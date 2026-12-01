using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// 创建并初始化管理器，启动跨场景游戏流程。
/// </summary>
public class Bootstrap : MonoBehaviour
{
    // ==================== 字段 ====================

    /// <summary>
    /// Instance：当前唯一的游戏启动入口。
    /// </summary>
    public static Bootstrap Instance;

    // _uiManager：界面管理器，负责加载、切换界面和更新玩家操作权限。
    private UIManager _uiManager;

    // _resourceManager：资源管理器，加载预制体和文本资源，并创建预制体实例。
    private ResourceManager _resourceManager;

    // _inputManager：输入管理器，提供玩家输入查询并发布界面快捷键事件。
    private InPutManager _inputManager;

    // _eventManager：事件管理器组件，保存和调用事件回调。
    private EventManager _eventManager;

    // _sceneLoader：场景加载器组件，处理场景切换。
    private SceneLoader _sceneLoader;

    // _textManager：文本管理器，读取文本表并按编号提供文字。
    private TextManager _textManager;

    // _gameStateManager：保存玩家操作与游戏时间推进权限的状态管理器。
    private GameStateManager _gameStateManager;

    // _timeManager：保存并推进游戏时间的管理器。
    private TimeManager _timeManager;

    // _itemManager：负责加载物品表，并按物品编号提供配置查询。
    private ItemManager _itemManager;

    // _inventoryData：保存本次游戏中玩家背包里的物品数量。
    private readonly InventoryData _inventoryData = new InventoryData();

    // ==================== Unity 生命周期 ====================

    /// <summary>
    /// 保留唯一启动入口，初始化管理器并启动游戏。
    /// </summary>
    void Awake()
    {
        // 第一步：检查入口，重复时销毁。
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 第二步：保存当前入口，跨场景保留对象。
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("Bootstrap 启动");

        // 第三步：创建管理器，再传入依赖。
        CreateManagers();
        InitializeManagers();

        // 第四步：执行游戏启动流程。
        StartGame();
    }

    // ==================== 初始化 ====================

    /// <summary>
    /// 创建所有管理器并保存组件引用。
    /// </summary>
    private void CreateManagers()
    {
        _resourceManager = CreateManager<ResourceManager>("ResourceManager");
        _uiManager = CreateManager<UIManager>("UIManager");
        _inputManager = CreateManager<InPutManager>("InputManager");
        _eventManager = CreateManager<EventManager>("EventManager");
        _sceneLoader = CreateManager<SceneLoader>("SceneLoader");
        _textManager = CreateManager<TextManager>("TextManager");
        _gameStateManager = CreateManager<GameStateManager>("GameStateManager");
        _timeManager = CreateManager<TimeManager>("TimeManager");
        _itemManager = CreateManager<ItemManager>("ItemManager");
    }

    /// <summary>
    /// 传入管理器依赖，完成事件订阅、配置加载和时钟初始化。
    /// </summary>
    private void InitializeManagers()
    {
        // 第一步：将依赖和共享背包交给界面管理器，并订阅界面事件。
        _uiManager.Initialize(
            _resourceManager,
            _eventManager,
            _gameStateManager,
            _timeManager,
            _textManager,
            _inventoryData);

        // 第二步：让输入管理器保存事件发布入口。
        _inputManager.Initialize(_eventManager);

        // 第三步：让场景加载器订阅场景加载请求。
        _sceneLoader.Initialize(_eventManager);

        // 第四步：加载文本表，供游戏启动后的交互查询。
        _textManager.Initialize(_resourceManager);

        // 第五步：让时间管理器保存状态管理器引用。
        _timeManager.Initialize(_gameStateManager);

        // 第六步：读取物品表，供游戏启动后按编号查询。
        _itemManager.Initialize(_resourceManager);
    }

    // ==================== 对外接口 ====================

    /// <summary>
    /// 获取已有的资源管理器。
    /// </summary>
    /// <returns>启动时创建的资源管理器组件。</returns>
    public ResourceManager GetResourceManager()
    {
        return _resourceManager;
    }

    /// <summary>
    /// 获取已有的输入管理器。
    /// </summary>
    /// <returns>启动时创建的输入管理器组件。</returns>
    public InPutManager GetInputManager()
    {
        return _inputManager;
    }

    /// <summary>
    /// 获取已有的文本管理器。
    /// </summary>
    /// <returns>启动时创建的文本管理器组件。</returns>
    public TextManager GetTextManager()
    {
        return _textManager;
    }

    /// <summary>
    /// 获取已有的状态管理器。
    /// </summary>
    /// <returns>启动时创建的状态管理器组件。</returns>
    public GameStateManager GetGameStateManager()
    {
        return _gameStateManager;
    }

    /// <summary>
    /// 获取已有的事件管理器。
    /// </summary>
    /// <returns>启动时创建的事件管理器组件。</returns>
    public EventManager GetEventManager()
    {
        return _eventManager;
    }

    /// <summary>
    /// 获取已有的时间管理器。
    /// </summary>
    /// <returns>启动时创建的时间管理器组件。</returns>
    public TimeManager GetTimeManager()
    {
        return _timeManager;
    }

    /// <summary>
    /// 获取玩家的背包数据。
    /// </summary>
    /// <returns>本次游戏共用的背包数据。</returns>
    public InventoryData GetInventoryData()
    {
        return _inventoryData;
    }

    // ==================== 核心逻辑 ====================

    /// <summary>
    /// 显示初始界面、请求进入农场并执行启动测试。
    /// </summary>
    private void StartGame()
    {

        // 第一步：显示常驻日期与时钟。
        _uiManager.ShowTimeUI();

        // 第二步：打开背包。
        _uiManager.OpenInventory();

        // 第三步：创建测试方块，成功后隐藏。
        // testCube：启动测试时创建的方块实例。
        GameObject testCube = _resourceManager.InstantiatePrefab("prefabs/TestCube");
        if (testCube != null)
        {
            testCube.SetActive(false);
        }

        // 第四步：发布农场场景加载请求。
        _eventManager.PublishString(GameEvents.LoadScene, GameScenes.FarmScene);

        // 第五步：验证启动后能根据物品编号查到显示名称。
        DeBugItemName();
    }

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    /// <summary>
    /// 创建管理器子对象并返回添加的组件。
    /// </summary>
    /// <param name="objectName">新建管理器对象的名称。</param>
    /// <typeparam name="T">需要添加的管理器组件类型。</typeparam>
    /// <returns>新对象上添加的管理器组件。</returns>
    private T CreateManager<T>(string objectName) where T : Component
    {
        // 第一步：创建管理器对象。
        // managerObject：新创建的管理器 GameObject。
        GameObject managerObject = new GameObject(objectName);

        // 第二步：放到 Bootstrap 下，随启动入口跨场景保留。
        managerObject.transform.SetParent(transform);

        // 第三步：添加组件并返回。
        // manager：添加到新对象上的管理器组件。
        T manager = managerObject.AddComponent<T>();
        return manager;
    }

    // ==================== 调试显示 ====================

    /// <summary>
    /// 验证物品编号、名称文本编号和显示名称的查询链路。
    /// </summary>
    private void DeBugItemName()
    {
        // item：用测试物品编号查到的配置。
        if (!_itemManager.TryGetItem(1001, out ItemDefinition item))
        {
            Debug.LogWarning("找不到测试物品 1001。");
            return;
        }

        // itemName：根据配置中的名称文本编号查到的显示名称。
        string itemName = _textManager.GetText(item.NameTextID);
        if (!string.IsNullOrEmpty(itemName))
        {
            Debug.Log($"物品 {item.ItemID} → TID {item.NameTextID} → {itemName}");
        }
    }
}
