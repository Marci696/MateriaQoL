using Dalamud.Game.Command;

namespace MateriaQoL;

internal interface ICommand
{
    string Command { get; }

    CommandInfo CommandInfo { get; }
}
