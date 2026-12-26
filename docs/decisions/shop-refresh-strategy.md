# Shop Goods Refresh Strategy

## 背景

命令面板的 `Refresh Shop Goods` 需要重建当前房间的商店商品。ETG 的购买流程会在商品位置实例化 `Sign_SoldOut`，然后销毁实际商品对象。旧实现只销毁商店控制器和蓝图，因此售罄标记会留在场景中，遮挡下一次刷新的商品。


## 当前实现

刷新流程按以下顺序执行：

1. 找到玩家当前房间内的 `BaseShopController`。
2. 从当前房间枚举 `tk2dBaseSprite`，销毁名称以 `Sign_SoldOut` 开头的售罄标记。
3. 从商店的 `m_itemControllers` 中注销并销毁旧商品控制器。
4. 通过反射调用游戏原生的 `BaseShopController.DoSetup()` 重建商品。

售罄标记从房间枚举，而不是从旧的 `ShopItemController` 读取位置。购买后旧控制器的 `sprite`、`transform` 可能已经进入 `BraveBehaviour` 的失效缓存状态，访问这些属性会抛出空引用异常并中断整个刷新流程。

## 反射依据

运行时反编译确认了以下原生行为：

* `BaseShopController.DoSetup()` 会根据商店配置重新创建 `ShopItemController`。
* `BaseShopController.PurchaseItem()` 会实例化 `Global Prefabs/Sign_SoldOut`。
* `BaseShopController.PurchaseItem()` 随后会注销并销毁已购买商品对象。

因此刷新必须同时清理售罄标记和旧商品控制器。直接复用原生 `DoSetup()` 可以保留 ETG 的商品选择、价格和房间注册逻辑。

## 诊断记录

排查时曾尝试按旧商品位置匹配售罄标记。购买后的控制器属性访问会触发 ETG 内部 `BraveBehaviour.GetCache()` 异常，导致 `DoSetup()` 根本没有执行。最终改为按当前房间枚举售罄标记，避免依赖已销毁商品的运行时属性。
