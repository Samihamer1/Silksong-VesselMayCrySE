using System;
using System.Collections.Generic;
using System.Text;

namespace VesselMayCrySE.Weapons
{
    internal class WeaponModeBase : WeaponBase
    {
        private ModeWeaponBase ParentWeapon;
        public WeaponModeBase(ModeWeaponBase parent) {
            ParentWeapon = parent;
        }

        public ModeWeaponBase GetParentWeapon()
        {
            return ParentWeapon;
        }
    }
}
