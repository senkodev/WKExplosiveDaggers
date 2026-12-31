using HarmonyLib;
using UnityEngine;

namespace ExplosiveDaggers
{
    // 1:1 Devil Daggers from Nebulaetrix's Mutators
    [HarmonyPatch(typeof(ENT_Player), "InteractCheck")]
    class Patch_Player_InteractCheck
    {
        static GameObject rebar;
        static float timer;

        static void Prefix(ENT_Player __instance, int hand)
        {
            if (!Plugin.Enabled) return;

            timer += Time.deltaTime;
            if (timer < 0.1f) return;
            timer = 0f;

            if (!InputManager.GetButton(__instance.hands[hand].fireButton).Pressed) return;

            if (rebar == null)
            {
                Item_Object item = CL_AssetManager.GetAssetGameObject("Item_Rebar_Explosive").GetComponent<Item_Object>();
                rebar = ((HandItem_Shoot)item.itemData.handItemAsset).projectile;
            }

            Transform cam = Camera.main.transform;
            Vector3 pos = Vector3.Lerp(__instance.transform.position, cam.position, 0.5f) - __instance.transform.forward * 0.25f;
            GameObject shot = Object.Instantiate(rebar, pos, Quaternion.LookRotation(cam.forward));
            shot.GetComponent<Projectile>().Initialize(cam.forward * 50f, __instance);

            CL_CameraControl.Shake(0.01f);
            __instance.AddForce(-cam.forward * (__instance.cCon.isGrounded ? 0.05f : 0.2f));
            __instance.DropHang();
        }
    }
}
