using BepInEx;
using HarmonyLib;
using System;
using UnityEngine;

namespace BOBegoneFogs
{
    [BepInPlugin(MOD_GUID, MOD_NAME, MOD_VERSION)]
    [HarmonyPatch]
    public class Plugin : BaseUnityPlugin
    {
        public const string MOD_GUID        = "157.BegoneFogs";
        public const string MOD_NAME        = "Begone Fogs";
        public const string MOD_VERSION     = "1.0.0";

        public static readonly Harmony HarmonyInstance = new(MOD_GUID);

        public static readonly string[] FogsEncounters =
        [
            "NPC_Fogs_1_Quest",
            "NPC_Fogs_2_Quest",
            "NPC_Fogs_3_Quest"
        ];

        public static readonly string[] FogsQuests =
        [
            Quest_GameIDs.FogsQuest1.ToString(),
            Quest_GameIDs.FogsQuest2.ToString(),
            Quest_GameIDs.FogsQuest3.ToString(),
        ];

        public void Awake()
        {
            HarmonyInstance.PatchAll();
        }

        [HarmonyPatch(typeof(ConditionEncounterSO), nameof(ConditionEncounterSO.MeetsConditions))]
        [HarmonyPostfix]
        public static void NoFogs_QuestEncounters_Postfix(ConditionEncounterSO __instance, ref bool __result)
        {
            var id = __instance.name;

            if (Array.IndexOf(FogsEncounters, id) < 0)
                return;

            __result = false;
        }

        [HarmonyPatch(typeof(CustomDialogByQuestRoomItem), nameof(CustomDialogByQuestRoomItem.SetSpecialBehaviour))]
        [HarmonyPostfix]
        public static void NoFogs_BossRoomInteractable_Postfix(CustomDialogByQuestRoomItem __instance)
        {
            var quest = __instance._QuestActivator;

            if(Array.IndexOf(FogsQuests, quest) < 0)
                return;

            __instance.gameObject.SetActive(false);
        }
    }
}
