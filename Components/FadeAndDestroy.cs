using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace VesselMayCrySE.Components
{
    internal class FadeAndDestroy : MonoBehaviour
    {
        private bool active = false;
        private float time = 0;
        private float timer = 0;

        private tk2dSprite? sprite;

        public void StartTimer(float time)
        {
            timer = 0;
            this.time = time;
            active = true;
            sprite = gameObject.GetComponent<tk2dSprite>();
        }

        private void Update()
        {
            if (time == 0) { return; }
            if (!gameObject.activeSelf) { return; }
            if (!active) { return; }

            timer += Time.deltaTime;

            if (timer > time)
            {
                GameObject.Destroy(gameObject);
            }

            float percentage = 1 - (timer / time);

            if (sprite == null) { return; }

            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, percentage);
        }
    }
}
