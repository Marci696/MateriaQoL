using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using KamiToolKit;

namespace MateriaQoL;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService]
    internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;

    [PluginService]
    internal static IDataManager DataManager { get; private set; } = null!;

    [PluginService]
    internal static IContextMenu ContextMenu { get; private set; } = null!;

    [PluginService]
    internal static IFramework Framework { get; private set; } = null!;

    [PluginService]
    internal static IChatGui ChatGui { get; private set; } = null!;

    [PluginService]
    internal static IPluginLog Log { get; private set; } = null!;

    [PluginService]
    internal static ICondition Condition { get; private set; } = null!;
    
    [PluginService]
    internal static ICommandManager CommandManager { get; private set; } = null!;


    private readonly RetrieveAllMateriaFromGearPiece.RetrieveAllMateriaFromGearPiece retrieveAllMateriaFromGearPiece;
    private readonly ExtractAllMateriaFromAllGearPieces.ExtractAllMateriaFromAllGearPieces extractAllMateriaFromAllGearPieces;

    public Plugin()
    {
        KamiToolKitLibrary.Initialize(PluginInterface);
        retrieveAllMateriaFromGearPiece = new RetrieveAllMateriaFromGearPiece.RetrieveAllMateriaFromGearPiece();
        extractAllMateriaFromAllGearPieces = new ExtractAllMateriaFromAllGearPieces.ExtractAllMateriaFromAllGearPieces();

        CommandManager.AddHandler(
            extractAllMateriaFromAllGearPieces.Command,
            extractAllMateriaFromAllGearPieces.CommandInfo
        );
    }

    public void Dispose()
    {
        retrieveAllMateriaFromGearPiece.Dispose();
        CommandManager.RemoveHandler(extractAllMateriaFromAllGearPieces.Command);
        KamiToolKitLibrary.Dispose();
        
    }
}
