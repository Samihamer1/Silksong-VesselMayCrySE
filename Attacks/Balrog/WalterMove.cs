using HutongGames.PlayMaker;
using Silksong.FsmUtil;
using System;
using System.Collections.Generic;
using System.Text;
using VesselMayCrySE.AnimationHandler;
using VesselMayCrySE.Components;

namespace VesselMayCrySE.Attacks.Balrog
{
    internal class WalterMove : BaseSpell
    {
        //NOTES FOR WALTER MOVE
        // Make sure invulnerability works properly with 2 damage hits
        // Adjust animation
        // Add a buff to the next attack to mimic bantam revenge
        public WalterMove(DevilCrestHandler handler) : base(handler)
        {
            EVENTNAME = EventNames.WALTERMOVE;
        }

        public override void CreateAttack()
        {
            if (fsm == null) { return; }

            FsmState AnticState = fsm.AddState("Walter Move Antic");
            AnticState.AddMethod(_ =>
            {
                Helper.HaltHornet();
            });
            AnticState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("WalterMoveAntic"));
            AnticState.AddWatchAnimationAction("END");

            FsmState MoveState = fsm.AddState("Walter Move");
            MoveState.AddMethod(_ =>
            {
                HeroController.instance.StartInvulnerable(1.2f);
            });
            MoveState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("WalterMove"));
            MoveState.AddWatchAnimationAction("FINISHED");

            FsmState EndState = fsm.AddState("Walter Move End");
            EndState.AddMethod(_ =>
            {
                StartCooldownTimer(8f);
            });

            FsmState RecoverState = fsm.AddState("Walter Move Recover");
            RecoverState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("WalterMoveRecover"));
            RecoverState.AddWatchAnimationAction("FINISHED");

            SetStateAsInit(AnticState.name);
            AnticState.AddTransition("END", RecoverState.name);
            AnticState.AddTransition("MOVE", MoveState.name);
            MoveState.AddTransition("FINISHED", EndState.name);
            RecoverState.AddTransition("FINISHED", EndState.name);
            SetStateAsEnd(EndState.name);
            
        }

        public override bool OnManualCooldown()
        {
            return false;
        }
    }
}
