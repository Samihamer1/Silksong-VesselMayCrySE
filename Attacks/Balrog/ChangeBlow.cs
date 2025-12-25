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
    internal class ChangeBlow : BaseNailArt
    {
        private NailSlash blowSlash;

        private void CreateObjects()
        {
            GameObject blowObject = new GameObject(AttackNames.REVOLVER); //CHANGE THIS!!
            blowObject.transform.parent = CrestManager.devilroot.transform;
            blowObject.transform.localPosition = new Vector3(-0.3f, 0, -0.01f);

            StandardSlash slash1 = blowObject.AddComponent<StandardSlash>();
            slash1.SetScale(new Vector3(1.25f, 1.25f, 1));
            slash1.SetNailDamageMultiplier(0.4f);
            slash1.SetAnimation(AnimationManager.GetBalrogAnimator(), "SlashEffect");
            slash1.SetColliderSize("CerberusSlash");
            slash1.CreateNailTravel(new Vector2(-5f, 0), 0.15f);

            blowSlash = blowObject.GetComponent<NailSlash>();
        }
        public override void CreateAttack()
        {
            if (fsm == null) { return; }

            CreateObjects();

            FsmState AttackState = fsm.AddState("Change Blow Attack");
            AttackState.AddMethod(_ =>
            {
                Helper.HaltHornet();
                blowSlash.StartSlash();

                if (DevilCrestHandler.Instance != null)
                {
                    DevilCrestHandler.Instance.ModeSwitch();
                }
            });
            AttackState.AddAnimationAction(AnimationManager.GetBalrogKickAnimator().GetClipByName("ChangeBlow"));
            AttackState.AddWatchAnimationAction("FINISHED");

            SetStateAsInit(AttackState.name);
            SetStateAsEnd(AttackState.name);
        }
    }
}
