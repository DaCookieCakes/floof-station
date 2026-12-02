using Content.Shared._Floof.MapLayer;

namespace Content.Server._Floof.MapLayer.Setup;

[ByRefEvent]
public readonly record struct MapLayerStackSetupEvent(MapLayerStack Stack);
