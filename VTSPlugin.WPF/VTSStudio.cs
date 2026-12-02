using System.Collections.ObjectModel;

namespace VTSPlugin;

/// <inheritdoc cref="IVTSHub"/>
public sealed class VTSStudio : IVTSHub
{
    public ObservableCollection<IVTSConnection> Connections => throw new NotImplementedException();
}