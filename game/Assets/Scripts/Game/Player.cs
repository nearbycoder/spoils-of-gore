using Spoils.Core; using UnityEngine;
namespace Spoils
{
    public sealed class Player : MonoBehaviour
    {
        public Camera Cam; CharacterController cc; public float Yaw, Pitch; float vy, bob, stepT, land, shake, eyeH = 1.62f, fovKick; public bool Grounded; public Vector3 Velocity; Game game; public static float Fov = 72; public static bool Calm;
        bool lifting; float liftT, liftDur; Vector3 liftA, liftB; float liftYaw; public Vector3 LastDig; public bool HasLastDig; bool footFlip; float wobble; public bool Lifting => lifting;
        public Vector3 Feet { get => transform.position; set { cc.enabled = false; transform.position = value; cc.enabled = true; vy = 0; } }
        public void Init(Game g)
        {
            game = g; cc = gameObject.AddComponent<CharacterController>(); cc.height = 1.7f; cc.radius = .32f; cc.center = new Vector3(0, .87f, 0); cc.stepOffset = .4f; cc.slopeLimit = 60; cc.skinWidth = .03f;
            var c = new GameObject("Eyes"); c.transform.SetParent(transform, false); c.tag = "MainCamera"; Cam = c.AddComponent<Camera>(); Cam.nearClipPlane = .05f; Cam.farClipPlane = 900; Cam.fieldOfView = Fov; Cam.clearFlags = CameraClearFlags.Skybox; Cam.allowHDR = true; c.AddComponent<AudioListener>();
        }
        public void Place(Vector3 p, float yaw) { Feet = p; Yaw = yaw; Pitch = -4; lifting = false; }
        public void Shake(float a) { if (!Calm) shake = Mathf.Max(shake, a); }
        public void Kick(float f) { if (!Calm) fovKick = Mathf.Max(fovKick, f); }
        public void Lift()
        {
            if (lifting) return; var w = game.World; var home = w.Gun.position + new Vector3(0, .1f, -4.4f); float far = (Feet - home).magnitude; bool atHome = far < 13 && Feet.y > -.5f && !(far > 5 && (game.S.BagCount >= game.S.Capacity * .5 || !HasLastDig)); if (atHome && !HasLastDig) { game.Hud.Toast("You're already at the gun. Dig something first.", 2); return; }
            lifting = true; liftT = 0; liftA = Feet; liftB = atHome ? LastDig : home; if (atHome) liftB.y = w.GroundAt(liftB.x, liftB.z) + .1f; float d = Vector3.Distance(liftA, liftB); liftDur = .85f + d / 95f; Sound.Play("mine", .9f, atHome ? .9f : 1); Gore.I.Burst(Feet + Vector3.up * .5f, .8f, 7, false); game.Fly.Flash(Feet + Vector3.up * .5f, new Color(1, .7f, .3f), 6, .35f); Shake(1.1f); game.Hud.Splatter(3); wobble = 1; var look = atHome ? liftB - liftA : w.Gun.position - liftB; liftYaw = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg; HasLastDig = true;
        }
        public void Tick(float dt)
        {
            var w = game.World; Yaw += Inputs.Look.x; Pitch = Mathf.Clamp(Pitch - Inputs.Look.y, -88, 86); if (Inputs.Lift) Lift();
            if (lifting)
            {
                liftT += dt / liftDur; float e = Mathf.SmoothStep(0, 1, liftT), arch = Mathf.Sin(e * Mathf.PI) * (3 + Vector3.Distance(liftA, liftB) * .16f); transform.position = Vector3.Lerp(liftA, liftB, e) + Vector3.up * arch; Yaw = Mathf.LerpAngle(Yaw, liftYaw, 1 - Mathf.Exp(-dt * 3 * (.3f + e))); Kick(5); Grounded = false; Look(dt);
                if (liftT >= 1) { lifting = false; Feet = liftB; land = .45f; wobble = 1; Shake(.6f); for (int i = 0; i < 6; i++) Gore.I.Fling(Feet + Vector3.up * 1.4f + Random.insideUnitSphere * 1.6f, Random.insideUnitSphere * 2); Gore.I.Gather(Cam.transform, 5); Gore.I.Splat(Feet, 1.1f); Sound.Play("splat", .8f, 1.15f); if ((Feet - w.Gun.position).magnitude < 5 && game.S.BagCount >= 1) game.LoadGun(); } return;
            }
            float speed = 5.6f * (float)game.S[Stat.Walk] * (Inputs.Sprint ? 1.5f : 1) * (w.Act == 2 ? 1.35f : w.Act == 1 ? 1.15f : 1); var q = Quaternion.Euler(0, Yaw, 0); var want = q * new Vector3(Inputs.Move.x, 0, Inputs.Move.y) * speed; Velocity = Vector3.Lerp(Velocity, want, 1 - Mathf.Exp(-dt * (Grounded ? 13 : 4)));
            var p = transform.position; var step = Velocity * dt; float gHere = w.GroundAt(p.x, p.z);
            // walls are places where the ground jumps; slopes are places where it doesn't
            bool Blocked(Vector3 d) { if (d.sqrMagnitude < 1e-8f) return false; var n = p + d + d.normalized * .28f; float g1 = w.GroundAt(n.x, n.z); return g1 - p.y > .75f + d.magnitude * 1.3f; }
            if (Blocked(step)) { var sx = new Vector3(step.x, 0, 0); var sz = new Vector3(0, 0, step.z); if (!Blocked(sx)) step = sx; else if (!Blocked(sz)) step = sz; else step = Vector3.zero; }
            float rise = w.GroundAt(p.x + step.x, p.z + step.z) - gHere; if (Grounded && rise > 0) step *= Mathf.Clamp(1 - rise / Mathf.Max(.001f, step.magnitude) * .38f, .5f, 1);
            if (Grounded && Inputs.Jump) { vy = 5.9f; Grounded = false; Sound.Play("jump", .5f); } vy -= 15.5f * dt; if (vy < -24) vy = -24;
            var flags = cc.Move(step + Vector3.up * vy * dt); p = transform.position; bool was = Grounded; Grounded = (flags & CollisionFlags.Below) != 0; float ground = w.GroundAt(p.x, p.z);
            if (p.y <= ground + .02f || was && vy <= 0 && p.y - ground < .5f) { if (!was && vy < -5) { land = Mathf.Min(.5f, -vy * .03f); Sound.Play(w.OnPile(p) ? "brass_b" : "step_b", .7f, .8f); } p.y = ground; cc.enabled = false; transform.position = p; cc.enabled = true; Grounded = true; } if (Grounded && vy < 0) vy = -1;
            var lim = w.Limit; if (Mathf.Abs(p.x) > lim.x || Mathf.Abs(p.z) > lim.y) { p.x = Mathf.Clamp(p.x, -lim.x, lim.x); p.z = Mathf.Clamp(p.z, -lim.y, lim.y); cc.enabled = false; transform.position = p; cc.enabled = true; }
            float v = new Vector2(Velocity.x, Velocity.z).magnitude; if (Grounded && v > .6f) { bob += dt * (4 + v * .9f); stepT += v * dt; if (stepT > 2.1f) { stepT = 0; footFlip = !footFlip; bool shells = w.OnPile(p); Sound.Play(shells ? footFlip ? "brass_a" : "brass_b" : footFlip ? "step_a" : "step_b", shells ? .32f : .42f, Random.Range(.9f, 1.12f)); if (shells) game.Fly.Puff(p + Vector3.up * .1f, w.OnPile(p) ? game.S.Pile.KindAt(p.x, p.z, p.y) : 0, 2, .5f); } }
            Look(dt);
        }
        void Look(float dt)
        {
            land = Mathf.Lerp(land, 0, dt * 9); shake = Mathf.MoveTowards(shake, 0, dt * 1.6f); fovKick = Mathf.Lerp(fovKick, 0, dt * 7); float amp = Calm ? 0 : .035f; var s = shake * shake * .09f; var n = new Vector3(Mathf.PerlinNoise(Time.time * 27, 0) - .5f, Mathf.PerlinNoise(0, Time.time * 27) - .5f, 0) * s;
            Cam.transform.localPosition = new Vector3(Mathf.Cos(bob * .5f) * amp * .6f, eyeH + Mathf.Sin(bob) * amp - land, 0) + n; wobble = Mathf.MoveTowards(wobble, 0, dt * .9f); float roll = Calm ? 0 : Mathf.Sin(Time.time * 15) * wobble * wobble * 7 + (lifting ? Mathf.Sin(liftT * 6.283f) * 14 : 0); Cam.transform.rotation = Quaternion.Euler(Pitch + n.y * 14, Yaw + n.x * 14, roll); Cam.fieldOfView = Fov + fovKick;
        }
        // ------------------------------------------------------------------ title and ending cameras
        Vector3 lookAt, gA, gB, gLook; float lookK = 1, lookDur = 1, glT = 1, glDur; Quaternion lookFrom;
        public void TitleView(World w) { Cam.transform.position = w.Spawn + new Vector3(0, 2.0f, .6f); Cam.transform.rotation = Quaternion.Euler(Pitch, Yaw, 0); Cam.fieldOfView = Fov - 8; }
        public void LookAt(Vector3 p, float dur) { lookAt = p; if (dur > .15f) { lookK = 0; lookDur = dur; lookFrom = Cam.transform.rotation; } else if (lookK >= 1) lookFrom = Cam.transform.rotation; }
        public void Glide(Vector3 to, Vector3 look, float dur) { gA = Feet; gB = to; glT = 0; glDur = dur; LookAt(look, dur); }
        public void EndTick(float dt)
        {
            if (glT < 1) { glT = Mathf.Min(1, glT + dt / glDur); float e = Mathf.SmoothStep(0, 1, glT); cc.enabled = false; transform.position = Vector3.Lerp(gA, gB, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 2.5f; }
            lookK = Mathf.Min(1, lookK + dt / lookDur); Cam.transform.localPosition = new Vector3(0, eyeH, 0); var q = Quaternion.LookRotation(lookAt - Cam.transform.position); Cam.transform.rotation = lookK < 1 ? Quaternion.Slerp(lookFrom, q, Mathf.SmoothStep(0, 1, lookK)) : Quaternion.Slerp(Cam.transform.rotation, q, 1 - Mathf.Exp(-dt * 6)); var a = Cam.transform.eulerAngles; Yaw = a.y; Pitch = a.x > 180 ? a.x - 360 : a.x; Cam.fieldOfView = Mathf.Lerp(Cam.fieldOfView, Fov - 14, dt * .6f);
        }
        public Ray Aim => new Ray(Cam.transform.position, Cam.transform.forward);
    }
}
