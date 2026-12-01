using UnityEngine;

/// <summary>
/// 保存物品表中的一条物品定义。
/// </summary>
public class ItemDefinition
{
    // ==================== 字段 ====================

    // ItemID：物品在物品表中的编号。
    public int ItemID { get; }

    // NameTextID：用于查询物品名称的文本编号。
    public int NameTextID { get; }

    // ==================== Unity 生命周期 ====================

    // ==================== 初始化 ====================

    /// <summary>
    /// 创建物品定义并保存两个编号。
    /// </summary>
    /// <param name="itemID">CSV 第一列的物品编号。</param>
    /// <param name="nameTextID">CSV 第二列的名称文本编号。</param>
    public ItemDefinition(int itemID, int nameTextID)
    {
        ItemID = itemID;
        NameTextID = nameTextID;
    }

    // ==================== 对外接口 ====================

    // ==================== 核心逻辑 ====================

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    // ==================== 调试显示 ====================
}
