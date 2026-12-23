using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Cloners;



using System.Reflection;
using Path = System.IO.Path;

namespace Hephaestus;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.alexkarpen.hephaestus";
    public string Name { get; init; } = "Hephaestus";
    public string Author { get; init; } = "alexkarpen";
    public List<string>? Contributors { get; init; } = ["alexkarpen"];
    public SemanticVersioning.Version Version { get; init; } = new("2.0.2");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    
    
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "https://github.com/alexkarpen/hephaestus/tree/csharp";
    public bool HasPrepatcher { get; init; } = false;
    public string License { get; init; } = "MIT";
}

// This line tells the class to load right after "TraderRegistration" occurs
[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 1)]
public class Hephaestus(
    ISptLogger<Hephaestus> logger,
    ModHelper modHelper,
    ImageRouter imageRouter,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    TimeUtil timeUtil,
    ICloner cloner,
    FluentTraderAssortCreator fluentAssortCreator, // This is a custom class we add for this mod, we made it injectable so it can be accessed like other classes here
    AddCustomTraderHelper addCustomTraderHelper, // This is a custom class we add for this mod, we made it injectable so it can be accessed like other classes here
    GenerateAssort generateAssortHelper
    )
    : IOnLoad
{
    private readonly TraderConfig _traderConfig = traderConfig;
    private readonly RagfairConfig _ragfairConfig = ragfairConfig;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // The Harmony patches are static and can't be injected, so they reach the helper through this handle
        HephaestusRuntime.GenerateAssort = generateAssortHelper;

        // A path to the mods files we use below
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        // A relative path to the trader icon to show
        var traderImagePath = Path.Combine(pathToMod, "db/Hephaestus.jpg");

        // The base json containing trader settings we will add to the server
        var traderBase = modHelper.GetJsonDataFromFile<TraderBase>(pathToMod, "db/base.json");

        // Create a helper class and use it to register our traders image/icon + set its stock refresh time
        imageRouter.AddRoute(traderBase.Avatar.Replace(".jpg", ""), traderImagePath);
        addCustomTraderHelper.SetTraderUpdateTime(_traderConfig, traderBase, 1600, 3600);

        // Add our trader to the config list, this lets it be seen by the flea market
        _ragfairConfig.Traders.TryAdd(traderBase.Id, true);

        addCustomTraderHelper.AddTraderWithEmptyAssortToDb(traderBase);
        fluentAssortCreator
            .CreateSingleAssortItem(ItemTpl.DRINK_PACK_OF_MILK)
            .AddStackCount(200)
            .AddBuyRestriction(10)
            .AddMoneyCost(Money.ROUBLES, 2000)
            .AddLoyaltyLevel(1)
            .Export(traderBase.Id);

        
        addCustomTraderHelper.AddTraderToLocales(traderBase, "Hephaestus", "You share the reseller license of your creations to Hephaestus and in return you get a hefty discount.");
        logger.Success("Added Hephaestus trader to server");
        new GetAssortPatchWeaponBuild().Enable();
        new GetAssortPatchWeaponDelete().Enable();
        new GetAssortPatchUserLogin().Enable();
        return Task.CompletedTask;
    }
}

/// <summary>
/// Gives the static Harmony patches access to the injected GenerateAssort
/// </summary>
public static class HephaestusRuntime
{
    public static GenerateAssort? GenerateAssort { get; set; }

    public static void RebuildInBackground()
    {
        var generateAssort = GenerateAssort;
        if (generateAssort == null)
        {
            return;
        }

        Task.Run(() =>
        {
            try
            {
                generateAssort.buildAssort();
            }
            catch (Exception exInner)
            {
                Console.WriteLine($"GetAssortPatch.buildAssort exception: {exInner}");
            }
        });
    }
}
