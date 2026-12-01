using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 加载物品表，并按物品编号提供配置查询。
/// </summary>
public class ItemManager : MonoBehaviour
{
    // ==================== 字段 ====================

    // _items：以物品编号为键，保存当前加载的物品定义。
    private readonly Dictionary<int, ItemDefinition> _items = new Dictionary<int, ItemDefinition>();

    // ==================== Unity 生命周期 ====================

    // ==================== 初始化 ====================

    /// <summary>
    /// 加载物品配置。
    /// </summary>
    /// <param name="resourceManager">用于读取 CSV 资源的资源管理器。</param>
    public void Initialize(ResourceManager resourceManager)
    {
        LoadItems(resourceManager);
    }

    // ==================== 对外接口 ====================

    /// <summary>
    /// 根据物品编号查找物品定义。
    /// </summary>
    /// <param name="itemId">要查找的物品编号。</param>
    /// <param name="item">查到的物品定义，未找到时为空。</param>
    /// <returns>找到物品时返回 true。</returns>
    public bool TryGetItem(int itemId, out ItemDefinition item)
    {
        return _items.TryGetValue(itemId, out item);
    }

    // ==================== 核心逻辑 ====================

    /// <summary>
    /// 读取物品表，把每条有效记录存入字典。
    /// </summary>
    /// <param name="resourceManager">用于加载物品表的资源管理器。</param>
    private void LoadItems(ResourceManager resourceManager)
    {
        // 第一步：加载物品表，加载失败时保留现有记录。
        // itemTable：Resources 中的物品表 CSV 资源。
        TextAsset itemTable = resourceManager.LoadTextAsset("Data/物品表");
        if (itemTable == null)
        {
            return;
        }

        // 第二步：清除旧记录，跳过表头逐行解析。
        _items.Clear();

        // rows：CSV 中的各行，第一行是表头。
        string[] rows = itemTable.text.Split('\n');

        // rowIndex：当前行的下标，从 1 开始跳过表头。
        for (int rowIndex = 1; rowIndex < rows.Length; rowIndex++)
        {
            // row：当前行的内容，去掉行尾的回车符。
            string row = rows[rowIndex].TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(row))
            {
                continue;
            }

            // columns：当前行的物品编号和名称 TID 两列。
            string[] columns = row.Split(',');

            // itemId：第一列的物品编号。
            // nameTextId：第二列的名称 TID。
            if (columns.Length != 2 ||
                !int.TryParse(columns[0], out int itemId) ||
                !int.TryParse(columns[1], out int nameTextId))
            {
                Debug.LogWarning($"物品表第 {rowIndex + 1} 行格式有误。");
                continue;
            }

            // 第三步：每个物品编号保留首条有效记录。
            if (_items.ContainsKey(itemId))
            {
                Debug.LogWarning($"物品表第 {rowIndex + 1} 行的物品编号重复：{itemId}");
                continue;
            }

            // item：根据当前行创建的物品配置。
            ItemDefinition item = new ItemDefinition(itemId, nameTextId);
            _items.Add(item.ItemID, item);
        }
    }

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    // ==================== 调试显示 ====================
}
