namespace Content.Shared._Floof.Ocean.Depth;

[ByRefEvent]
public readonly record struct SurfacesChangedEvent(EntityUid Map, Box2 Area);
