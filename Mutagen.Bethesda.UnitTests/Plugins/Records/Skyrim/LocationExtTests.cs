using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Testing.AutoData;
using Shouldly;

namespace Mutagen.Bethesda.UnitTests.Plugins.Records.Skyrim;

public class LocationExtTests
{
    [Theory, MutagenModAutoData]
    public void TestGetAllReferences(
        SkyrimMod modBase,
        SkyrimMod modOverride1,
        SkyrimMod modOverride2,
        Npc npcBase,
        PlacedNpc placedNpcBase,
        Npc npcOverride,
        PlacedNpc placedNpcOverride
    )
    {
        // Not using AutoData since we care about which mod the location is defined in
        var locationBase = modBase.Locations.AddNew();
        var locationOverride1 = modOverride1.Locations.GetOrAddAsOverride(locationBase);
        var locationOverride2 = modOverride2.Locations.GetOrAddAsOverride(locationBase);

        var loadOrder = new LoadOrder<SkyrimMod>([modBase, modOverride1, modOverride2]);
        var linkCache = loadOrder.ToImmutableLinkCache();

        // Base defines a ref type
        // Override adds a second
        // Second override removes the first override's ref type
        locationBase.LocationRefTypeReferencesStatic = [new() { Ref = placedNpcBase.ToLink() }];
        locationOverride1.LocationRefTypeReferencesAdded = [new() { Ref = placedNpcOverride.ToLink() }];
        locationOverride2.LocationRefTypeReferencesRemoved = [placedNpcOverride.ToLink()];

        locationBase.PersistentActorReferencesStatic = [new() { Actor = placedNpcBase.ToLink() }];
        locationOverride1.PersistentActorReferencesAdded = [new() { Actor = placedNpcOverride.ToLink() }];
        locationOverride2.PersistentActorReferencesRemoved = [placedNpcOverride.ToLink()];

        locationBase.UniqueActorReferencesStatic = [new() { Ref = placedNpcBase.ToLink(), Actor = npcBase.ToLink() }];
        locationOverride1.UniqueActorReferencesAdded = [new() { Ref = placedNpcOverride.ToLink(), Actor = npcOverride.ToLink() }];
        locationOverride2.UniqueActorReferencesRemoved = [npcOverride.ToLink()];

        locationBase.InitiallyDisabledReferencesStatic = [placedNpcBase.ToLink()];
        locationOverride1.InitiallyDisabledReferencesAdded = [placedNpcOverride.ToLink()];
        // No removed field here
        //locationOverride2.InitiallyDisabledReferencesRemoved = [placedNpcOverride.ToLink()];

        locationBase.EnableParentReferencesStatic = [new() { Ref = placedNpcBase.ToLink() }];
        locationOverride1.EnableParentReferencesAdded = [new() { Ref = placedNpcOverride.ToLink() }];
        // No removed field here
        //locationOverride2.EnableParentReferencesRemoved = [placedNpcOverride.ToLink()];

        void CheckGetAllRefs(
            ILocationGetter winningOverride,
            ModKey highestOverrideModKey,
            IEnumerable<FormKey> expectedRemovable,
            IEnumerable<FormKey> expectedIrremovable)
        {
            winningOverride.AllLocationRefTypesReferences(linkCache, highestOverrideModKey)
                .Select(rt => rt.Ref.FormKey).ShouldBe(expectedRemovable, ignoreOrder: true);
            winningOverride.AllPersistentActorReferences(linkCache, highestOverrideModKey)
                .Select(rt => rt.Actor.FormKey).ShouldBe(expectedRemovable, ignoreOrder: true);
            winningOverride.AllUniqueActorReferences(linkCache, highestOverrideModKey)
                .Select(rt => rt.Ref.FormKey).ShouldBe(expectedRemovable, ignoreOrder: true);
            winningOverride.AllInitiallyDisabledReferences(linkCache, highestOverrideModKey)
                .Select(rt => rt.FormKey).ShouldBe(expectedIrremovable, ignoreOrder: true);
            winningOverride.AllEnableParentReferences(linkCache, highestOverrideModKey)
                .Select(rt => rt.Ref.FormKey).ShouldBe(expectedIrremovable, ignoreOrder: true);
        }
        CheckGetAllRefs(locationBase, modBase.ModKey, [placedNpcBase.FormKey], [placedNpcBase.FormKey]);
        CheckGetAllRefs(locationOverride1, modOverride1.ModKey, [placedNpcBase.FormKey, placedNpcOverride.FormKey], [placedNpcBase.FormKey, placedNpcOverride.FormKey]);
        CheckGetAllRefs(locationOverride2, modOverride2.ModKey, [placedNpcBase.FormKey], [placedNpcBase.FormKey, placedNpcOverride.FormKey]);
    }
}
