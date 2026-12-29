// UtilMath.ClampRadians() brings an angle into the [0, 2π] range by repeated subtraction or addition :
//
//   public static double ClampRadians(double angle)
//   {
//       while (angle > 2π) angle -= 2π;
//       while (angle < 0.0) angle += 2π;
//       return angle;
//   }
//
// The time this takes grows with the angle, and past about 1e17 radians the loop never ends : 2π is then less
// than the precision of a double, so subtracting it doesn't change the angle. The same goes for an infinite angle.
//
// The only stock caller is TransferMath.AlignmentTime(), used by the maneuver tool. The angle it passes grows
// with (source orbit / target orbit)^1.5. In a system with a far away star, that angle becomes huge when a vessel
// enters the star's SOI, and the game freezes. The maneuver tool doesn't have to be open for this to happen.
//
// We use the remainder instead, as the stock UtilMath.ClampRadiansTwoPI() does. Angles already in the range
// are returned unchanged, as in stock. An infinite angle now gives NaN.

using System;

namespace KSPCommunityFixes.BugFixes;

internal class ClampRadiansFreeze : BasePatch
{
    private const double TwoPI = 2.0 * Math.PI;

    protected override Version VersionMin => new(1, 12, 0);

    protected override void ApplyPatches()
    {
        AddPatch(PatchType.Override, typeof(UtilMath), nameof(UtilMath.ClampRadians));
    }

    private static double UtilMath_ClampRadians_Override(double angle)
    {
        if (angle >= 0.0 && angle <= TwoPI)
            return angle;

        angle %= TwoPI;
        return angle < 0.0 ? angle + TwoPI : angle;
    }
}
