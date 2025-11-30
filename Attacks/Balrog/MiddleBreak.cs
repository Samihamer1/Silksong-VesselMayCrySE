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
    internal class MiddleBreak : BaseNailArt
    {
        private NailSlash middleBreak;

        private void CreateObjects()
        {
            GameObject punchObject = new GameObject(AttackNames.REVOLVER); //CHANGE THIS!!
            punchObject.transform.parent = CrestManager.devilroot.transform;
            punchObject.transform.localPosition = new Vector3(-0.3f, 0, -0.01f);
            punchObject.transform.SetRotation2D(320);

            StandardSlash slash1 = punchObject.AddComponent<StandardSlash>();
            slash1.SetScale(new Vector3(0.75f, 0.75f, 1));
            slash1.SetNailDamageMultiplier(0.6f);
            slash1.SetMagnitude(0);
            slash1.SetAnimation(AnimationManager.GetBalrogAnimator(), "MiddleBreakEffect");
            slash1.CreateNailTravel(new Vector2(-4f, 0), 0.2f);

            DamageEnemies damage = punchObject.GetComponent<DamageEnemies>();
            damage.multiHitter = true;
            damage.stepsPerHit = 4;

            //Manual collider size for special case
            punchObject.GetComponent<PolygonCollider2D>().points = new Vector2[]
            {
                new Vector2(-0.1f, -0.3f),
                new Vector2(-0.05f, -1.5f),
                new Vector2(-3.14f, -3),
                new Vector2(-3.4f, -2.5f),
                new Vector2(-1, 0.5f),
            };

            middleBreak = punchObject.GetComponent<NailSlash>();
        }
        public override void CreateAttack()
        {
            if (fsm == null) { return; }

            CreateObjects();

            FsmState AnticState = fsm.AddState("Middle Break Antic");
            AnticState.AddMethod(_ =>
            {
                Helper.HaltHornet();
            });
            AnticState.AddAnimationAction(AnimationManager.GetBalrogAnimator().GetClipByName("MiddleBreak"));
            AnticState.AddWatchAnimationActionTrigger("FINISHED");

            FsmState ReleaseState = fsm.AddState("Middle Break Release");
            ReleaseState.AddMethod(_ =>
            {
                middleBreak.StartSlash();
            });
            ReleaseState.AddWatchAnimationAction("FINISHED");

            SetStateAsInit(AnticState.name);
            AnticState.AddTransition("FINISHED", ReleaseState.name);
            SetStateAsEnd(ReleaseState.name);
        }
    }
}
