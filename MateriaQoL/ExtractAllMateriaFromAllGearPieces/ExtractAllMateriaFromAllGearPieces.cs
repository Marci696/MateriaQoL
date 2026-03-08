using System.Collections.Generic;
using Dalamud.Game.Command;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.Interop;
using Lumina.Excel.Sheets;
using MateriaQoL;

namespace MateriaQoL.ExtractAllMateriaFromAllGearPieces;

public unsafe class ExtractAllMateriaFromAllGearPieces : ICommand
{
    public string Command => "/materiaqol-extract";

    public CommandInfo CommandInfo => new CommandInfo(Run)
    {
        ShowInHelp = true,
        HelpMessage = "Extract all materia (spiritbond) from all gear pieces."
    };

    private void Run(string _, string __)
    {
        var extractableItems = GetExtractableItems();
        
        var excel = Plugin.DataManager.Excel.GetSheet<Item>();
        foreach (var extractableItem in extractableItems)
        {
            var itemRow = excel.GetRow(extractableItem.Value->ItemId);
            
            Plugin.Log.Debug($"Found extractable item: {itemRow.Name.ToString()}");
        }
        

        if (extractableItems.Count == 0)
        {
            return;
        }
    }

    private List<Pointer<InventoryItem>> GetExtractableItems()
    {
        var inventoryManager = InventoryManager.Instance();

        InventoryType[] inventoryContainersTypes =
        [
            InventoryType.Inventory1,
            InventoryType.Inventory2,
            InventoryType.Inventory3,
            InventoryType.Inventory4,
            InventoryType.ArmoryOffHand,
            InventoryType.ArmoryHead,
            InventoryType.ArmoryBody,
            InventoryType.ArmoryHands,
            InventoryType.ArmoryWaist,
            InventoryType.ArmoryLegs,
            InventoryType.ArmoryFeets,
            InventoryType.ArmoryEar,
            InventoryType.ArmoryNeck,
            InventoryType.ArmoryWrist,
            InventoryType.ArmoryRings,
            InventoryType.ArmorySoulCrystal,
            InventoryType.ArmoryMainHand,
        ];
        
        var extractableItems = new List<Pointer<InventoryItem>>();
        
        foreach (var inventoryContainerType in inventoryContainersTypes)
        {
            var container = inventoryManager->GetInventoryContainer(inventoryContainerType);

            for (var i = 0; i < container->Size; i++)
            {
                var item = container->GetInventorySlot(i);

                if (item->ItemId == 0)
                {
                    continue;
                }

                if (item->IsCollectable())
                {
                    continue;
                }

                if (item->GetSpiritbondOrCollectability() < 10_000)
                {
                    continue;
                }
                
                extractableItems.Add(item);
            }
        }
        
        return extractableItems;
    }
}
