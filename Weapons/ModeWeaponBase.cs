using System;
using System.Collections.Generic;
using System.Text;

namespace VesselMayCrySE.Weapons
{
    internal class ModeWeaponBase : WeaponBase
    {
        public WeaponBase baseWeapon;
        public WeaponBase altWeapon;
        public WeaponBase currentWeapon;

        public override void Initialise()
        {
            baseWeapon.Initialise();
            altWeapon.Initialise();
            currentWeapon = baseWeapon;
        }

        public void ModeSwitch()
        {
            if (currentWeapon == baseWeapon)
            {
                currentWeapon = altWeapon;
                return;
            }
            currentWeapon = baseWeapon;
        }

        public WeaponBase GetCurrentWeapon()
        {
            return currentWeapon;
        }

        public override string? GetName()
        {
            if (currentWeapon != null)
            {
                return currentWeapon.GetName();
            }
            return base.GetName();
        }

        public override HeroController.ConfigGroup GetConfigGroup()
        {
            if (currentWeapon != null)
            {
                return currentWeapon.GetConfigGroup();
            }
            return base.GetConfigGroup();
        }

        public override void HorizontalSpell()
        {
            if (currentWeapon != null)
            {
                currentWeapon.HorizontalSpell();
                return;
            }
            base.HorizontalSpell();
        }

        public override void UpSpell()
        {
            if (currentWeapon != null)
            {
                currentWeapon.UpSpell();
                return;
            }
            base.UpSpell();
        }
        public override void DownSpell()
        {
            if (currentWeapon != null)
            {
                currentWeapon.DownSpell();
                return;
            }
            base.DownSpell();
        }

        public override string GetWeaponEvent()
        {
            if (currentWeapon != null)
            {
                return currentWeapon.GetWeaponEvent();
            }
            return base.GetWeaponEvent();
        }
    }
}
