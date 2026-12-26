// Copyright (C) 2026 camellia2077
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU GPLv3 or later.

using System;

namespace EtgGameplayDashboard
{
    internal sealed class StartItemPresetGrantService
    {
        private readonly GrantCommandService _pickupGrantService;
        private readonly PlayerDebugCommandService _resourceGrantService;
        private readonly LoadoutRuleEditorService _loadoutRuleEditorService;
        private readonly Func<EtgPickupCatalogEntry[]> _pickupCatalogProvider;
        private readonly Random _random = new Random();

        public StartItemPresetGrantService(
            GrantCommandService pickupGrantService,
            PlayerDebugCommandService resourceGrantService,
            LoadoutRuleEditorService loadoutRuleEditorService,
            Func<EtgPickupCatalogEntry[]> pickupCatalogProvider)
        {
            _pickupGrantService = pickupGrantService;
            _resourceGrantService = resourceGrantService;
            _loadoutRuleEditorService = loadoutRuleEditorService;
            _pickupCatalogProvider = pickupCatalogProvider;
        }

        public GrantCommandExecutionResult Generate(PlayerController player, LoadoutPresetEditorEntry preset)
        {
            if ((object)player == null || preset == null || _pickupGrantService == null || _resourceGrantService == null || _loadoutRuleEditorService == null)
            {
                return GrantCommandExecutionResult.Localized(false, "result.loadout_editor.generate_unavailable");
            }

            EtgPickupCatalogEntry[] catalog = _pickupCatalogProvider != null
                ? _pickupCatalogProvider() ?? new EtgPickupCatalogEntry[0]
                : new EtgPickupCatalogEntry[0];
            int grantedCount = 0;
            int failedCount = 0;
            for (int rowIndex = 0; preset.PreviewRows != null && rowIndex < preset.PreviewRows.Length; rowIndex++)
            {
                LoadoutPresetPreviewRow row = preset.PreviewRows[rowIndex];
                if (row == null || row.PickupIds == null || row.PickupIds.Length == 0)
                {
                    continue;
                }

                bool isRandomPool = row.LabelKey == "gui.loadout_editor.preset_preview.random";
                int pickupCount = isRandomPool ? 1 : row.PickupIds.Length;
                for (int pickupIndex = 0; pickupIndex < pickupCount; pickupIndex++)
                {
                    int pickupId = isRandomPool
                        ? row.PickupIds[_random.Next(row.PickupIds.Length)]
                        : row.PickupIds[pickupIndex];
                    GrantCommandExecutionResult result = GrantCatalogPickup(player, pickupId, catalog);
                    CountResult(result, ref grantedCount, ref failedCount);
                }
            }

            LoadoutRuleEditorEntry[] configuredPickups = _loadoutRuleEditorService.GetPresetPickupEntries(preset.Id);
            for (int pickupIndex = 0; configuredPickups != null && pickupIndex < configuredPickups.Length; pickupIndex++)
            {
                LoadoutRuleEditorEntry configuredPickup = configuredPickups[pickupIndex];
                for (int count = 0; configuredPickup != null && count < configuredPickup.Count; count++)
                {
                    CountResult(
                        _resourceGrantService.GrantStartItemPickup(player, configuredPickup.PickupType),
                        ref grantedCount,
                        ref failedCount);
                }
            }

            // An empty preset is a valid no-op: nothing was configured to grant, so it is not an error.
            bool succeeded = failedCount == 0;
            return GrantCommandExecutionResult.Localized(
                succeeded,
                "result.loadout_editor.generate_complete",
                preset.DisplayName,
                grantedCount,
                failedCount);
        }

        private GrantCommandExecutionResult GrantCatalogPickup(PlayerController player, int pickupId, EtgPickupCatalogEntry[] catalog)
        {
            for (int catalogIndex = 0; catalog != null && catalogIndex < catalog.Length; catalogIndex++)
            {
                EtgPickupCatalogEntry pickup = catalog[catalogIndex];
                if (pickup != null && pickup.PickupId == pickupId)
                {
                    return _pickupGrantService.GrantCatalogPickup(player, pickup);
                }
            }

            return GrantCommandExecutionResult.Localized(false, "result.error.selected_pickup_missing");
        }

        private static void CountResult(GrantCommandExecutionResult result, ref int grantedCount, ref int failedCount)
        {
            if (result != null && result.Succeeded)
            {
                grantedCount++;
            }
            else
            {
                failedCount++;
            }
        }
    }
}
