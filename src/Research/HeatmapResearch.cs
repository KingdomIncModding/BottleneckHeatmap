using KingdomFoundation.Api;
using UnityEngine;

namespace KingdomBottleneckHeatmap
{
    internal static class HeatmapResearch
    {
        internal const string ResearchId = BottleneckHeatmapPlugin.Id + ".unlock";
        internal const string PrerequisiteId = "supply_depot";
        internal const long CostSilver = 10L;
        internal const long RawGoldPerSilver = 100L;

        internal static bool Unlocked => FoundationApi.World.IsInKingdom && FoundationApi.Progression.HasTech(ResearchId);

        internal static ITechNode Register(FoundationModContext context)
        {
            var node = context.Register(new TechNodeDefinition(
                ResearchId,
                "Bottleneck Heatmap",
                BottleneckHeatmapPlugin.Id,
                "Bottleneck Heatmap",
                new Vector2(560, 0),
                "Color-code workshop nodes and pipes by bottleneck status: Running, Starved, Clogged, Full Storage, and Idle.",
                research: TechNodeOptions.Create(
                    nodeKind: "Utility",
                    fixedCost: new GameMoney("Gold", CostSilver * RawGoldPerSilver),
                    requirements: new[] { PrerequisiteId },
                    iconName: "Icons_17")));
            node.Clicked += OnResearchUnlocked;
            return node;
        }

        static void OnResearchUnlocked(ITechNode node)
        {
            var plugin = BottleneckHeatmapPlugin.Instance;
            if (plugin != null)
            {
                FoundationIntegration.SyncModBarToggle(plugin.IsHeatmapEnabled);
                plugin.RefreshAllOverlays();
            }
        }
    }
}
