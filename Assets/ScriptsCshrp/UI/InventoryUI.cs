using TMPro;
using UnityEngine;

/// <summary>
/// 显示背包中的物品数量。
/// </summary>
public class InventoryUI : UIBase
{
    // ==================== 字段 ====================

    // _itemCountText：用于显示物品数量的预制体文字组件。
    [SerializeField] private TMP_Text _itemCountText;

    // ==================== Unity 生命周期 ====================

    // ==================== 初始化 ====================

    // ==================== 对外接口 ====================

    /// <summary>
    /// 更新背包中的物品数量文字。
    /// </summary>
    /// <param name="count">要显示的物品数量。</param>
    public void SetItemCountText(int count)
    {
        _itemCountText.text = count.ToString();
    }

    // ==================== 核心逻辑 ====================

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    // ==================== 调试显示 ====================
}
