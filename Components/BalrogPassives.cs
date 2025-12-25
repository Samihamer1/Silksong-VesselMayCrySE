using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace VesselMayCrySE.Components
{
    public class BalrogPassives : MonoBehaviour
    {
        //ignition variables
        private bool inIgnition = false;
        private float hitsToIgnite = 10f;
        private float ignitionDuration = 12f;
        private float lastIgnition = 0f;

        //heat meter variables
        private float heatMeter = 0f;
        private float maxHeatMeter = 100f;
        private float heatIncreasePerNailDamage = 10f;

        //welter move variables
        private float welterCooldown = 9f;
        private float lastWelter = 0f;
        private float welterTime = 0.1f;
        private bool inWelter = false;

        private void Start()
        {
            // Implement passive abilities or effects for the Balrog mode here.
        }

        public bool CanWelter()
        {
            DevilCrestHandler? handler = DevilCrestHandler.Instance;
            if (handler == null) { return false; }
            if (!handler.IsDevilEquipped()) { return false; }
            if (!handler.isWeaponEquipped(WeaponNames.BALROG)) { return false; }

            if (!inWelter) { return false; }

            return true;
        }

        public void PrepareWelter()
        {
            DevilCrestHandler? handler = DevilCrestHandler.Instance;
            if (handler == null) { return; }
            if (!handler.IsDevilEquipped()) { return; }
            if (!handler.isWeaponEquipped(WeaponNames.BALROG)) { return; }

            //Check cooldown
            if (Time.time - lastWelter < welterCooldown) { return; }

            //Welter can be prepared now
            HeroController.instance.StartInvulnerable(welterTime);
            inWelter = true;

            StartCoroutine(WelterTimer());
        }

        private IEnumerator WelterTimer()
        {
            yield return new WaitForSeconds(welterTime);
            inWelter = false;
        }

        public void ActivateWelter()
        {
            if (!inWelter) { return; }
            inWelter = false;

            lastWelter = Time.time;
            // Implement Welter move activation logic here.

            HeroController.instance.StartInvulnerable(2);

            StartCoroutine(WelterEffects());
        }

        private IEnumerator WelterEffects()
        {
            for (int i = 0; i < 10; i++)
            {
                CreateHornetShadow();
                yield return new WaitForSeconds(0.05f);
            }
        }

        private void CreateHornetShadow()
        {
            GameObject hornet = HeroController.instance.gameObject;
            tk2dSpriteAnimator hornetAnimator = hornet.GetComponent<tk2dSpriteAnimator>();
            tk2dSpriteAnimationFrame currentFrame = hornetAnimator.CurrentClip.frames[hornetAnimator.CurrentFrame];

            GameObject shadow = new GameObject("Shadow");
            shadow.transform.position = hornet.transform.position;
            shadow.transform.rotation = hornet.transform.rotation;
            shadow.transform.localScale = hornet.transform.localScale;

            shadow.AddComponent<tk2dSprite>();
            tk2dSpriteAnimator animator = shadow.AddComponent<tk2dSpriteAnimator>();
            animator.Library = hornetAnimator.Library;
            animator.SetSprite(currentFrame.spriteCollection, currentFrame.spriteId);
            animator.Sprite.color = new Color(0,0,0, 1f);

            FadeAndDestroy destroy = shadow.AddComponent<FadeAndDestroy>();
            destroy.StartTimer(0.4f);
        }

    }
}
