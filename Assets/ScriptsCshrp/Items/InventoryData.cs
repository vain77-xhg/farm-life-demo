using System.Collections.Generic;

/// <summary>
/// 保存玩家背包中的物品编号和数量。
/// </summary>
public class InventoryData
{
    // ==================== 字段 ====================

    // _itemCounts：以物品编号为键，保存玩家拥有的数量。
    private readonly Dictionary<int, int> _itemCounts = new Dictionary<int, int>();

    // ==================== Unity 生命周期 ====================

    // ==================== 初始化 ====================

    // ==================== 对外接口 ====================

    /// <summary>
    /// 查询指定物品的数量。
    /// </summary>
    /// <param name="itemId">要查询的物品编号。</param>
    /// <returns>当前数量，背包里没有该物品时返回 0。</returns>
    public int GetItemCount(int itemId)
    {
        // count：字典中该物品的数量。
        return _itemCounts.TryGetValue(itemId, out int count) ? count : 0;
    }

    /// <summary>
    /// 把指定数量的物品放入背包。
    /// </summary>
    /// <param name="itemId">要添加的物品编号。</param>
    /// <param name="amount">本次添加的数量。</param>
    public void AddItem(int itemId, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        // 写入相加后的总数，首次添加时会创建这条记录。
        _itemCounts[itemId] = GetItemCount(itemId) + amount;
    }

    /// <summary>
    /// 尝试从背包扣除指定数量的物品。
    /// </summary>
    /// <param name="itemId">要扣除的物品编号。</param>
    /// <param name="amount">本次要扣除的数量。</param>
    /// <returns>扣除成功时返回 true。</returns>
    public bool TryRemoveItem(int itemId, int amount)
    {
        // 第一步：检查要扣除的数量。
        if (amount <= 0)
        {
            return false;
        }

        // 第二步：确认背包中的数量足够。
        // currentCount：背包里该物品的当前数量。
        int currentCount = GetItemCount(itemId);
        if (currentCount < amount)
        {
            return false;
        }

        // 第三步：更新剩余数量，扣完后删除该物品的记录。
        // remainingCount：扣除后剩余的数量。
        int remainingCount = currentCount - amount;
        if (remainingCount == 0)
        {
            _itemCounts.Remove(itemId);
        }
        else
        {
            _itemCounts[itemId] = remainingCount;
        }

        return true;
    }

    // ==================== 核心逻辑 ====================

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    // ==================== 调试显示 ====================
}
