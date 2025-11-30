using System;
using System.Collections.Generic;
using System.Text;

namespace VesselMayCrySE.Weapons
{
    internal class BalrogWeapon : ModeWeaponBase
    {
        public BalrogWeapon()
        {
            baseWeapon = new BalrogWeaponBlow(this);
            altWeapon = new BalrogWeaponKick(this);
            currentWeapon = baseWeapon;
        }
    }
}
