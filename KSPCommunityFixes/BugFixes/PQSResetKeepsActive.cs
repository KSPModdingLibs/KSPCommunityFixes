// PQS.ResetSphere() destroys the quads and clears isAlive and isStarted, but not isActive. PSystemSetup resets the
// spheres of the bodies it isn't starting on every switch to the space center, a flight or the editor, so after a
// flight low over a moon, the PQS of that moon is still flagged as active there, with nothing to show. The flag is
// only cleared when the sphere is started again, by StartSphere().
//
// In stock, the ResetAndWaitCoroutine left running by ResetAndWait() does that once the sphere gets disabled (editor,
// main menu). PQSCoroutineLeak properly stops that coroutine in ResetSphere(), so with it the flag can survive several
// scene switches, until something starts the sphere again (a visit to the tracking station does).
//
// Stock has no visible symptom, but mods rely on the flag : EVE draws the eclipse shadow of every body whose PQS is
// active over the whole screen. With a planet pack where Kerbin casts a shadow on its moons, the space center turns
// black at night after such a flight. Kopernicus doesn't unload the on demand textures of the body for the same reason.

using System;

namespace KSPCommunityFixes.BugFixes;

internal class PQSResetKeepsActive : BasePatch
{
    protected override Version VersionMin => new(1, 8, 0);

    protected override void ApplyPatches()
    {
        AddPatch(PatchType.Postfix, typeof(PQS), nameof(PQS.ResetSphere));
    }

    private static void PQS_ResetSphere_Postfix(PQS __instance)
    {
        if (!__instance.isAlive)
            __instance.isActive = false;
    }
}
