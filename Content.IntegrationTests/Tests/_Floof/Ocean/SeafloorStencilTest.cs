using System.Collections.Generic;
using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.Shared._Floof.Ocean.Terrain;
using Content.Shared._Floof.Ocean.Terrain.Surfaces;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Floof.Ocean;

[TestFixture]
public sealed class SeafloorStencilTest : GameTest
{
    [SidedDependency(Side.Server)] private IPrototypeManager _sProtoMan = default!;

    [Test]
    [Description("Every seafloor stencil decodes.")]
    public async Task StencilsDecode()
    {
        var broken = new List<string>();

        await Server.WaitAssertion(() =>
        {
            foreach (var proto in _sProtoMan.EnumeratePrototypes<SeafloorStencilPrototype>())
            {
                if (!SeafloorStencil.TryDecode(proto, out _, out var error))
                    broken.Add($"{proto.ID}: {error}");
            }
        });

        Assert.That(broken, Is.Empty);
    }

    [Test]
    [Description("Every stencil a terrain's POIs reference exists, and random stencil lists aren't empty.")]
    public async Task PoiStencilsExist()
    {
        var broken = new List<string>();

        await Server.WaitAssertion(() =>
        {
            foreach (var terrain in _sProtoMan.EnumeratePrototypes<SeafloorTerrainPrototype>())
            {
                for (var i = 0; i < terrain.Pois.Count; i++)
                {
                    var where = $"{terrain.ID} POI {i}";
                    switch (terrain.Pois[i].Surface)
                    {
                        case StencilSurfaceModifier stencil:
                            CheckStencil(where, stencil.Stencil, broken);
                            break;
                        case RandomStencilSurfaceModifier random:
                            if (random.Stencils.Count == 0)
                                broken.Add($"{where}: empty stencil list");

                            foreach (var id in random.Stencils)
                            {
                                CheckStencil(where, id, broken);
                            }
                            break;
                    }
                }
            }
        });

        Assert.That(broken, Is.Empty);
    }

    private void CheckStencil(string where, ProtoId<SeafloorStencilPrototype> id, List<string> broken)
    {
        if (!_sProtoMan.HasIndex(id))
            broken.Add($"{where}: unknown stencil {id}");
    }
}
