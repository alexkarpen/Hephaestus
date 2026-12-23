using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Launcher;
using System.Reflection;


namespace Hephaestus;

public class GetAssortPatchUserLogin : AbstractPatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(LauncherV2Controller).GetMethod(
            nameof(LauncherV2Controller.Login))!;
    }

    
    [PatchPostfix]
    public static void Postfix()
    {
        HephaestusRuntime.RebuildInBackground();
    }
}
