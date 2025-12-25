using HutongGames.PlayMaker;
using Silksong.FsmUtil;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using VesselMayCrySE.AnimationHandler;
using VesselMayCrySE.Attacks.Slashes;
using VesselMayCrySE.Components;

namespace VesselMayCrySE.Attacks.Balrog
{
    internal class ChangeKick : BaseNailArt
    {
        private NailSlash kickSlash;

        private void CreateObjects()
        {
            GameObject kickObject = new GameObject(AttackNames.REVOLVER); //CHANGE THIS!!
            kickObject.transform.parent = CrestManager.devilroot.transform;
            kickObject.transform.localPosition = new Vector3(-0.9f, 0, -0.01f);

            StandardSlash slash1 = kickObject.AddComponent<StandardSlash>();
            slash1.SetScale(new Vector3(1.4f, 1.4f, 1));
            slash1.SetNailDamageMultiplier(0.6f);
            slash1.SetAnimation(AnimationManager.GetBalrogAnimator(), "ChangeKickEffect");
            slash1.SetColliderSize("BalrogFlyDragon1");

            kickSlash = kickObject.GetComponent<NailSlash>();
        }
        public override void CreateAttack()
        {
            if (fsm == null) { return; }

            CreateObjects();

            FsmState AttackState = fsm.AddState("Change Kick Attack");
            AttackState.AddMethod(_ =>
            {
                Helper.HaltHornet();
                kickSlash.StartSlash();

                if (DevilCrestHandler.Instance != null)
                {
                    DevilCrestHandler.Instance.ModeSwitch();
                }
            });
            AttackState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("ChangeKick"));
            AttackState.AddWatchAnimationAction("FINISHED");

            SetStateAsInit(AttackState.name);
            SetStateAsEnd(AttackState.name);
        }
    }
}
