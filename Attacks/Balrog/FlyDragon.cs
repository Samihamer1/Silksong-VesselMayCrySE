using HutongGames.PlayMaker;
using Silksong.FsmUtil;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using VesselMayCrySE.AnimationHandler;
using VesselMayCrySE.Attacks.Slashes;

namespace VesselMayCrySE.Attacks.Balrog
{
    internal class FlyDragon : BaseNailArt
    {
        //NOTES FOR FLY DRAGON
        // reduce damage
        // forward velocity on initial punch
        // upward velocity on second punch (slight)
        // bounce on hit on second punch
        // change attack names too

        private NailSlash punch1;
        private NailSlash punch2;
        private void CreateObjects()
        {
            GameObject punchObject = new GameObject(AttackNames.REVOLVER); //CHANGE THIS!!
            punchObject.transform.parent = CrestManager.devilroot.transform;
            punchObject.transform.localPosition = new Vector3(-0.9f, 0, -0.01f);

            StandardSlash slash1 = punchObject.AddComponent<StandardSlash>();
            slash1.SetScale(new Vector3(2f, 2f, 1));
            slash1.SetNailDamageMultiplier(0.6f);
            slash1.SetMagnitude(0);
            slash1.SetAnimation(AnimationManager.GetBalrogAnimator(), "FlyDragonEffect1");
            slash1.SetColliderSize("BalrogFlyDragon1");

            GameObject punchObject2 = new GameObject(AttackNames.REVOLVER); //CHANGE THIS!!
            punchObject2.transform.parent = CrestManager.devilroot.transform;
            punchObject2.transform.localPosition = new Vector3(-1.4f, 0.8f, -0.01f);

            StandardSlash slash2 = punchObject2.AddComponent<StandardSlash>();
            slash2.SetScale(new Vector3(1.75f, 2f, 1));
            slash2.SetNailDamageMultiplier(0.7f);
            slash2.SetAnimation(AnimationManager.GetBalrogAnimator(), "FlyDragonEffect2");
            slash2.SetColliderSize("BalrogFlyDragon2");

            punch1 = punchObject.GetComponent<NailSlash>();
            punch2 = punchObject2.GetComponent<NailSlash>();


            DamageEnemies damage1 = punch1.gameObject.GetComponent<DamageEnemies>();
            damage1.dealtDamageFSM = fsm;
            damage1.damageFSMEvent = "ATTACK LANDED";
            damage1.contactFSMEvent = "ATTACK LANDED";
            damage1.dealtDamageFSMEvent = "ATTACK LANDED";

            DamageEnemies damage2 = punch2.gameObject.GetComponent<DamageEnemies>();
            damage2.dealtDamageFSM = fsm;
            damage2.damageFSMEvent = "ATTACK LANDED";
            damage2.contactFSMEvent = "ATTACK LANDED";
            damage2.dealtDamageFSMEvent = "ATTACK LANDED";
            damage2.directionSourceOverride = DamageEnemies.DirectionSourceOverrides.AwayFromHero;

        }

        public override void CreateAttack()
        {
            if (fsm == null) { return; }

            CreateObjects();

            FsmState AnticState = fsm.AddState("Fly Dragon Antic");
            AnticState.AddMethod(_ =>
            {
                Helper.HaltHornet();
            });
            AnticState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("Dash Attack Antic"));
            AnticState.AddWatchAnimationAction("FINISHED");

            FsmState Punch1State = fsm.AddState("Fly Dragon Punch 1");
            Punch1State.AddMethod(_ =>
            {
                float facing = HeroController.instance.cState.facingRight ? 1f : -1f;
                HeroController.instance.gameObject.GetComponent<Rigidbody2D>().SetVelocity(15f * facing, 0f);
                punch1.StartSlash();
            });
            Punch1State.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("Fly Dragon Punch 1"));
            Punch1State.AddWatchAnimationAction("FINISHED");

            FsmState Punch1HitState = fsm.AddState("Fly Dragon Punch 1 Hit");
            Punch1HitState.AddMethod(_ =>
            {
                Helper.HaltHornet();
            });
            Punch1HitState.AddWatchAnimationAction("FINISHED");

            FsmState Punch2State = fsm.AddState("Fly Dragon Punch 2");
            Punch2State.AddMethod(_ =>
            {
                HeroController.instance.gameObject.GetComponent<Rigidbody2D>().SetVelocity(0, 8f);
                punch2.StartSlash();
            });
            Punch2State.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("Fly Dragon Punch 2"));
            Punch2State.AddWatchAnimationAction("FINISHED");

            FsmState RecoverState = fsm.AddState("Fly Dragon Recover");
            RecoverState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("Dash Attack Recover"));
            RecoverState.AddWatchAnimationAction("FINISHED");

            FsmState BounceState = fsm.AddState("Fly Dragon Bounce");
            BounceState.AddMethod(_ =>
            {
                HeroController.instance.SetStartWithDashStabBounce();
                HeroController.instance.StartDownspikeInvulnerability();
            });

            SetStateAsInit(AnticState.name);
            AnticState.AddTransition("FINISHED", Punch1State.name);
            Punch1State.AddTransition("FINISHED", RecoverState.name);
            Punch1State.AddTransition("ATTACK LANDED", Punch1HitState.name);
            Punch1HitState.AddTransition("FINISHED", Punch2State.name);
            Punch2State.AddTransition("FINISHED", RecoverState.name);          
            Punch2State.AddTransition("ATTACK LANDED", BounceState.name);
            SetStateAsEnd(BounceState.name);
            SetStateAsEnd(RecoverState.name);
        }
    }
}
