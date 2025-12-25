using HarmonyLib;
using Mono.Security.Authenticode;
using System;
using System.Collections.Generic;
using System.Reflection;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.UIElements;
using VesselMayCrySE.AnimationHandler;
using VesselMayCrySE.Components;
using VesselMayCrySE.EffectHandler;
using VesselMayCrySE.UIHandler;

namespace VesselMayCrySE;

[HarmonyPatch]
public static class Patches
{
    //This patch is specifically because I use resources from runtime, mainly for HeroController.instance.
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            ResourceLoader.InitOnHeroLoad();
            AnimationManager.InitAnimations();
            EffectManager.Initialise();
            CrestManager.AddCrest();
        }
        catch (Exception ex)
        {
            VesselMayCrySEPlugin.Instance.LogError(ex.Message + "\n" + ex.StackTrace); // goes to BepInEx/LogOutput.log
        }
        
    }

    //Nail Art charge time patch
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.instance.CurrentNailChargeTime), MethodType.Getter)]
    [HarmonyPostfix]
    private static void ModifyChargeTime(ref float __result)
    {
        if (HeroController.instance.playerData.CurrentCrestID == "Devil")
        {
            __result = 0.45f;
        }        
    }

    //Nail Art charge begin time patch
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.instance.CurrentNailChargeBeginTime), MethodType.Getter)]
    [HarmonyPostfix]
    private static void ModifyBeginTime(ref float __result)
    {
        if (HeroController.instance.playerData.CurrentCrestID == "Devil")
        {
            __result = 0.25f;
        }
    }

    //Nail Art charge while relinquished patch
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.instance.SetAllowNailChargingWhileRelinquished))]
    [HarmonyPostfix]
    private static void NailChargeWhileRelinquished(ref bool value)
    {
        if (DevilCrestHandler.Instance != null) {
            if (DevilCrestHandler.Instance.IsDevilEquipped())
            {
                HeroController.instance.allowNailChargingWhileRelinquished = true;
            }
        }
    }

    //Patching TakeDamage to know when enemies are hit
    [HarmonyPatch(typeof(HealthManager), nameof(HealthManager.TakeDamage))]
    [HarmonyPrefix]
    private static void SendHitToManager(ref HitInstance hitInstance)
    {
        if (HeroController.instance == null) { return; }

        DevilCrestHandler handler = HeroController.instance.gameObject.GetComponent<DevilCrestHandler>();
        if (handler == null) { return; }

        handler.HitLanded(hitInstance);


        if (!hitInstance.IsHeroDamage) { return; } //Must be a hero attack
        if (!handler.IsDevilEquipped()) { return; } // Must have devil crest equipped

        //Apply style damage nerfs if in Hard Mode
        if (handler.GetCurrentDifficulty() == Difficulties.DevilDifficulty.HARD) {

            StyleMeter? style = handler.GetStyleMeter();
            if (style != null) {
                hitInstance.Multiplier *= style.GetDamageMultiplier(); //Apply damage multiplier based on style rank
            }
        }

        
        //Continue with base nerf
        if (handler.GetTrigger().IsInTrigger()) { return; } // If in trigger, ignore the damage nerf
        
        if (handler.GetCurrentDifficulty() != Difficulties.DevilDifficulty.STANDARD) { return; } //Only Standard has this nerf. Hard gets the style variant.
        hitInstance.Multiplier *= 0.75f; //Reduce player damage by 25% while using Devil.
    }

    //function for both TakeDamage and TakeQuickDamage
    private static bool GotHit()
    {
        if (HeroController.instance == null) { return true; }
        DevilCrestHandler handler = HeroController.instance.GetComponent<DevilCrestHandler>();
        if (handler == null) { return true; }

        //Walter move invulnerability check
        //Unsure if this should be here, but fine for now

        BalrogPassives? balrogPassives = handler.GetBalrogPassives();
        if (balrogPassives != null)
        {
            if (balrogPassives.CanWelter())
            {
                balrogPassives.ActivateWelter();
                return false; //Negate damage
            }
        }

        //As usual invulnerability check
        if (!HeroController.instance.CanTakeDamage()) { return true; }

        handler.GotHit();

        return true;
    }

    //Patching TakeDamage to know when player was hit
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.instance.TakeDamage), typeof(GameObject), typeof(GlobalEnums.CollisionSide), typeof(int), typeof(GlobalEnums.HazardType), typeof(GlobalEnums.DamagePropertyFlags))]
    [HarmonyPrefix]
    private static bool SendGotHitToManager(ref int damageAmount)
    {
        return GotHit();
    }

    //Patching TakeQuickDamage to do the same as above
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.instance.TakeQuickDamage), typeof(int), typeof(bool), typeof(bool))]
    [HarmonyPrefix]
    private static bool SendQuickGotHitToManager(ref int damageAmount)
    {
        return GotHit();
    }


    //letting devilcrest know that we dashed
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.Dash))]
    [HarmonyPostfix]
    private static void DashPatch()
    {
        DevilCrestHandler? handler = DevilCrestHandler.Instance;
        if (handler == null) { return; }
        handler.Dashed();
    }

    //for the skill icons
    [HarmonyPatch(typeof(HudCanvas), nameof(HudCanvas.Awake))]
    [HarmonyPostfix]
    private static void HudTest()
    {
        HudCanvas.instance.gameObject.AddComponent<CanvasUI>();        
    }

    //For inventory patches
    [HarmonyPatch(typeof(InventoryItemSelectableDirectional), nameof(InventoryItemSelectableDirectional.Awake))]
    [HarmonyPostfix]
    private static void InventoryTest(InventoryItemSelectableDirectional __instance)
    {
        if (__instance.name != "Change Crest Button") { return; }
        if (__instance is InventoryItemSelectableButtonEvent button)
        {
            try
            {
                button.gameObject.AddComponent<DevilMenuUI>();
            }
            catch (Exception ex)
            {
                VesselMayCrySEPlugin.Instance.LogError(ex.Message + "\n" + ex.StackTrace); // goes to BepInEx/LogOutput.log
            }

            
        }
    }
}
