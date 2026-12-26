// Copyright (C) 2026 camellia2077
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU GPLv3 or later.

using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Dungeonator;
using UnityEngine;

namespace EtgGameplayDashboard
{
    internal sealed partial class RoomDebugCommandService
    {
        private static readonly FieldInfo ShopItemControllersField = typeof(BaseShopController).GetField("m_itemControllers", InstanceFlags);
        private static readonly MethodInfo ShopDoSetupMethod = typeof(BaseShopController).GetMethod("DoSetup", InstanceFlags);
        private static readonly FieldInfo ShopRoomField = typeof(BaseShopController).GetField("m_room", InstanceFlags);

        public static GrantCommandExecutionResult RefreshCurrentRoomShopGoods(PlayerController player)
        {
            if ((object)player == null)
            {
                return GrantCommandExecutionResult.Localized(false, "result.common.player_not_ready");
            }

            RoomHandler room = player.CurrentRoom;
            if ((object)room == null)
            {
                return GrantCommandExecutionResult.Localized(false, "result.common.room_not_ready");
            }

            if (ShopItemControllersField == null || ShopDoSetupMethod == null || ShopRoomField == null)
            {
                return GrantCommandExecutionResult.Localized(false, "result.room.shop_refresh.failed");
            }

            int refreshedShopCount = 0;
            try
            {
                List<BaseShopController> shops = room.GetComponentsAbsoluteInRoom<BaseShopController>();
                if (shops.Count == 0)
                {
                    BaseShopController[] allShops = UnityEngine.Object.FindObjectsOfType<BaseShopController>();
                    for (int index = 0; index < allShops.Length; index++)
                    {
                        BaseShopController candidate = allShops[index];
                        if ((object)candidate != null && ShopRoomField.GetValue(candidate) == room)
                        {
                            shops.Add(candidate);
                        }
                    }
                }

                for (int shopIndex = 0; shopIndex < shops.Count; shopIndex++)
                {
                    BaseShopController shop = shops[shopIndex];
                    if ((object)shop == null)
                    {
                        continue;
                    }

                    IList oldControllers = ShopItemControllersField.GetValue(shop) as IList;
                    if (oldControllers != null)
                    {
                        RemoveSoldOutSigns(room);

                        for (int itemIndex = 0; itemIndex < oldControllers.Count; itemIndex++)
                        {
                            ShopItemController oldController = oldControllers[itemIndex] as ShopItemController;
                            if (!oldController)
                            {
                                continue;
                            }

                            if (room.IsRegistered(oldController))
                            {
                                room.DeregisterInteractable(oldController);
                            }

                            ItemBlueprintItem blueprint = oldController.item as ItemBlueprintItem;
                            if ((object)blueprint != null)
                            {
                                UnityEngine.Object.Destroy(blueprint.gameObject);
                            }

                            UnityEngine.Object.Destroy(oldController.gameObject);
                        }
                    }

                    ShopDoSetupMethod.Invoke(shop, null);
                    refreshedShopCount++;
                }
            }
            catch
            {
                return GrantCommandExecutionResult.Localized(false, "result.room.shop_refresh.failed");
            }

            return refreshedShopCount > 0
                ? GrantCommandExecutionResult.Localized(true, "result.room.shop_refresh.success", refreshedShopCount)
                : GrantCommandExecutionResult.Localized(false, "result.room.shop_refresh.none");
        }

        private static void RemoveSoldOutSigns(RoomHandler room)
        {
            if ((object)room == null)
            {
                return;
            }

            List<tk2dBaseSprite> sprites = room.GetComponentsAbsoluteInRoom<tk2dBaseSprite>();
            if (sprites == null || sprites.Count == 0)
            {
                return;
            }

            for (int spriteIndex = 0; spriteIndex < sprites.Count; spriteIndex++)
            {
                tk2dBaseSprite sprite = sprites[spriteIndex];
                if ((object)sprite == null || string.IsNullOrEmpty(sprite.name) ||
                    !sprite.name.StartsWith("Sign_SoldOut", System.StringComparison.Ordinal))
                {
                    continue;
                }

                // Vanilla registers the sold-out sign in the room where it was
                // instantiated. Enumerating the current room avoids touching the
                // destroyed ShopItemController and removes every stale sign before
                // the shop recreates its item controllers.
                UnityEngine.Object.Destroy(sprite.gameObject);
            }
        }
    }
}
