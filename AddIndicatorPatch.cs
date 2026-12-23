using EFT;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace Solarint.GrenadeIndicator
{
    internal class AddIndicatorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // GameWorldUnityTickListener.Create is inlined into its caller in the IL2CPP build,
            // so a patch on it would never run.
            return typeof(GameWorld).GetMethod(nameof(GameWorld.RegisterPlayer));
        }

        [PatchPostfix]
        public static void PatchPostfix(GameWorld __instance, IPlayer iPlayer)
        {
            try {
                if (iPlayer == null || !iPlayer.IsYourPlayer) {
                    return;
                }
                if (__instance.GetComponent<GrenadeIndicatorComponent>() == null) {
                    __instance.gameObject.AddComponent<GrenadeIndicatorComponent>();
                }
            }
            catch (Exception ex) {
                Logger.LogError(ex);
            }
        }
    }
}