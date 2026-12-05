using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Testing.AutoData;
using Shouldly;

namespace Mutagen.Bethesda.UnitTests.Plugins.Cache.Linking;

public static class LinkCacheOverrideMixInTests
{
    [Theory, MutagenModAutoData]
    public static void GetPreviousOverrides(SkyrimMod mod1, SkyrimMod mod2, SkyrimMod mod3)
    {
        var record1 = mod1.Locations.AddNew();
        record1.EditorID = nameof(record1);
        var record2 = mod2.Locations.GetOrAddAsOverride(record1);
        record2.EditorID = nameof(record2);
        var record3 = mod3.Locations.GetOrAddAsOverride(record1);
        record3.EditorID = nameof(record3);

        var loadOrder = new LoadOrder<ISkyrimModGetter>()
        {
            mod1,
            mod2,
            mod3,
        };
        var cache = loadOrder.ToImmutableLinkCache();

        void CheckOverrides(ModKey from, ResolveTarget target, IEnumerable<ILocationGetter> expected)
        {
            cache.GetPreviousOverrides(record1, from, target).Select(r => r.EditorID)
                .ShouldBe(expected.Select(r => r.EditorID));
        }

        CheckOverrides(mod2.ModKey, ResolveTarget.Winner, [record1]);
        CheckOverrides(mod3.ModKey, ResolveTarget.Winner, [record2, record1]);

        CheckOverrides(mod2.ModKey, ResolveTarget.Origin, [record1]);
        CheckOverrides(mod3.ModKey, ResolveTarget.Origin, [record1, record2]);
    }
}
