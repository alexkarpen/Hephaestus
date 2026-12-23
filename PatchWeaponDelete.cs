using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using System.Reflection;


namespace Hephaestus;

public class GetAssortPatchWeaponDelete : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        // Specify the exact overload: (MongoId, PresetBuildActionRequestData)
        return typeof(BuildController).GetMethod(
            nameof(BuildController.RemoveBuild))!;
    }


    [PatchPostfix]
    public static void Postfix()
    {
        HephaestusRuntime.RebuildInBackground();
    }
}
