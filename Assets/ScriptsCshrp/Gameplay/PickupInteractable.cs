using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 响应拾取交互，把地面物品放入玩家背包。
/// </summary>
public class PickupInteractable : InteractableObject
{
    // ==================== 字段 ====================

    // _itemID：这件地面物品在物品表里的编号。
    [SerializeField] public int _itemID = 1001;

    // _amount：一次拾取放进背包的数量。
    [SerializeField] public int _amount = 1;

    // ==================== Unity 生命周期 ====================

    // ==================== 初始化 ====================

    // ==================== 对外接口 ====================

    // ==================== 核心逻辑 ====================

    /// <summary>
    /// 把物品放入玩家背包，随后停用地面物体。
    /// </summary>
    public override void Interact()
    {
        // 第一步：确认拾取数量有效。
        if (_amount <= 0)
        {
            return;
        }

        // 第二步：取得玩家的背包并加入物品。
        // inventoryData：Bootstrap 保存的共享背包数据。
        InventoryData inventoryData = Bootstrap.Instance.GetInventoryData();
        inventoryData.AddItem(_itemID, _amount);

        // currentCount：加入后背包里该物品的总数。
        int currentCount = inventoryData.GetItemCount(_itemID);
        Debug.Log($"拾取物品 {_itemID} × {_amount}，背包现有 {currentCount} 个。");

        // 第三步：停用地面物体和它的碰撞体。
        gameObject.SetActive(false);
    }

    // ==================== 事件响应 ====================

    // ==================== 内部辅助 ====================

    // ==================== 调试显示 ====================
}
