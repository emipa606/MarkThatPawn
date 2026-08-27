using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using RimWorld;
using Verse;

namespace MarkThatPawn;

public static class PawnBadgeLoader
{
    public static void LoadAllPawnBadges()
    {
        var badgeDefType = GenTypes.GetTypeInAnyAssembly("RR_PawnBadge.BadgeDef");
        if (badgeDefType == null || !typeof(Def).IsAssignableFrom(badgeDefType))
        {
            Log.Warning("[MarkThatPawn]: PawnBadge type RR_PawnBadge.BadgeDef was not found, skipping badge import");
            return;
        }

        var iconField =
            badgeDefType.GetField("icon", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var iconProperty =
            badgeDefType.GetProperty("icon", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        var badgeDefs = DefDatabase<Def>.AllDefsListForReading.Where(def => badgeDefType.IsInstanceOfType(def))
            .ToList();
        var listOfBadgeFolders = new List<string>();

        Log.Message(
            $"[MarkThatPawn]: Pawn Badge mod loaded, trying to generate marker-sets of {badgeDefs.Count} badge definitions");

        foreach (var badgeDef in badgeDefs)
        {
            var iconPath = iconField?.GetValue(badgeDef) as string ?? iconProperty?.GetValue(badgeDef, null) as string;
            if (string.IsNullOrEmpty(iconPath))
            {
                continue;
            }

            if (iconPath == null)
            {
                continue;
            }

            var lastSlashIndex = iconPath.LastIndexOf('/');
            if (lastSlashIndex <= 0)
            {
                continue;
            }

            var iconBasePath = iconPath[..lastSlashIndex];
            if (listOfBadgeFolders.Contains(iconBasePath))
            {
                continue;
            }

            listOfBadgeFolders.Add(iconBasePath);
        }

        foreach (var badgeFolder in listOfBadgeFolders)
        {
            var iconName = badgeFolder;
            if (badgeFolder.Contains("/"))
            {
                iconName = badgeFolder[(badgeFolder.LastIndexOf('/') + 1)..];
            }

            var badgeMarkerDef = new MarkerDef
            {
                defName =
                    $"PawnBadge_{Regex.Replace(iconName, @"\s+", "", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1))}",
                label = $"{iconName} - PawnBadge",
                description = $"{iconName} - Generated from PawnBadge definition",
                graphicPrefix = badgeFolder
            };
            badgeMarkerDef.LoadAllTexturesInFolder();
            DefGenerator.AddImpliedDef(badgeMarkerDef);
        }

        Log.Message(
            $"[MarkThatPawn]: Imported all pawn badges into {listOfBadgeFolders.Count} marker-sets");
    }
}