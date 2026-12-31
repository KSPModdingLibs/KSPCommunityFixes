using System;
using System.Collections.Generic;
using KSP.UI.Screens;

namespace KSPCommunityFixes.BugFixes
{
    // The app launcher layout is rebuilt when switching between a scene where it is at the top of the
    // screen (main menu, flight) and one where it is at the bottom. Every button is then added to the
    // new layout with UIList.AddItem(), which activates its GameObject, including for the buttons that
    // are in the hidden lists. DetermineVisibilityOfAllApps() runs next but doesn't touch a button that
    // is already in a hidden list, so any button that should be hidden both before and after the scene
    // switch ends up visible.
    internal class HiddenAppLauncherButtons : BasePatch
    {
        protected override Version VersionMin => new Version(1, 8, 0);

        protected override void ApplyPatches()
        {
            AddPatch(PatchType.Postfix, typeof(ApplicationLauncher), nameof(ApplicationLauncher.SpawnSimpleLayout));
        }

        static void ApplicationLauncher_SpawnSimpleLayout_Postfix(ApplicationLauncher __instance)
        {
            DeactivateButtons(__instance.appListHidden);
            DeactivateButtons(__instance.appListModHidden);
        }

        static void DeactivateButtons(List<ApplicationLauncherButton> buttons)
        {
            foreach (ApplicationLauncherButton button in buttons)
            {
                if (button.IsNotNullOrDestroyed())
                    button.gameObject.SetActive(false);
            }
        }
    }
}
