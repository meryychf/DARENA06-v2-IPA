using UnityEngine;

public enum Pose { Stand, Sit, Lie }

// procedural limb animation: idle, walk, run, sit, lie
public class Rig : MonoBehaviour
{
    public Pose pose;
    public float speed;
    Transform body, legL, legR, armL, armR;
    Quaternion qll, qlr, qal, qar;
    float phase;

    public void Bind(Transform b)
    {
        body = b;
        foreach (var t in b.GetComponentsInChildren<Transform>())
        {
            if (t.name == "LegL") { legL = t; qll = t.localRotation; }
            if (t.name == "LegR") { legR = t; qlr = t.localRotation; }
            if (t.name == "ArmL") { armL = t; qal = t.localRotation; }
            if (t.name == "ArmR") { armR = t; qar = t.localRotation; }
        }
    }

    public void FaceTo(float yaw) => transform.localRotation = Quaternion.Euler(0, yaw, 0);

    void Update()
    {
        phase += Time.deltaTime * speed * 2.6f;
        float swing = speed > .1f ? Mathf.Sin(phase) * Mathf.Min(55, 14 * speed) : Mathf.Sin(Time.time * 1.5f) * 2;
        float leg = pose == Pose.Sit ? -85 : speed > .1f ? swing : 0;
        if (legL) legL.localRotation = qll * Quaternion.Euler(leg, 0, 0);
        if (legR) legR.localRotation = qlr * Quaternion.Euler(pose == Pose.Sit ? -85 : -leg, 0, 0);
        if (armL) armL.localRotation = qal * Quaternion.Euler(-swing, 0, 0);
        if (armR) armR.localRotation = qar * Quaternion.Euler(swing, 0, 0);
        body.localRotation = pose == Pose.Lie ? Quaternion.Euler(-90, 180, 0) : Quaternion.identity;
        body.localPosition = pose == Pose.Lie ? new Vector3(-.8f, .7f, -.8f) : new Vector3(0, pose == Pose.Sit ? -.35f : 0, 0);
    }
}

public class Player : MonoBehaviour
{
    const float kWalk = 2.2f, kRun = 5f, kJump = 5f, kGravity = 14f, kCamDist = 4f;
    public Rig rig;
    public float yaw, pitch = 30;
    CharacterController cc;
    Camera cam;
    float vy, stepTimer;

    public static Player Create()
    {
        var rig = World.Person(null, Vector3.zero, new Color(.95f, .95f, .95f), new Color(.06f, .06f, .07f),
                               new Color(.05f, .12f, .06f), false, "fatih");
        var p = rig.gameObject.AddComponent<Player>();
        p.rig = rig;
        p.cc = rig.gameObject.AddComponent<CharacterController>();
        p.cc.center = new Vector3(0, .9f, 0);
        p.cc.height = 1.8f;
        p.cc.radius = .3f;
        p.cam = Camera.main != null ? Camera.main : new GameObject("Cam").AddComponent<Camera>();
        if (p.cam.GetComponent<AudioListener>() == null) p.cam.gameObject.AddComponent<AudioListener>();
        p.cam.farClipPlane = 260;
        p.cam.nearClipPlane = .1f;
        p.cam.clearFlags = CameraClearFlags.SolidColor;
        p.cam.backgroundColor = new Color(.5f, .72f, .92f);
        return p;
    }

    public void SetDriving(bool on)
    {
        cc.enabled = !on;
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = !on;
    }

    public void Warp(Vector3 pos)
    {
        cc.enabled = false; transform.SetPositionAndRotation(pos, Quaternion.identity); cc.enabled = true; vy = 0;
    }

    void Update()
    {
        var g = Game.I;
        if (g.driving != null) return;
        bool free = g.playing && g.lines.Count == 0 && rig.pose == Pose.Stand;
        var input = free ? Pad.move : Vector2.zero;
        var dir = Quaternion.Euler(0, yaw, 0) * new Vector3(input.x, 0, input.y);
        float speed = Pad.run && g.data.energy > 5 ? kRun : kWalk;
        if (dir.sqrMagnitude > .01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12 * Time.deltaTime);
        rig.speed = dir.magnitude * speed;
        if (cc.isGrounded && vy < 0) vy = -2;
        if (free && Pad.jump && cc.isGrounded) vy = kJump;
        vy -= kGravity * Time.deltaTime;
        if (rig.speed > .5f && cc.isGrounded && (stepTimer -= Time.deltaTime) <= 0) { Sfx.Play(Sfx.Step); stepTimer = 1.2f / rig.speed; }
        if (rig.pose == Pose.Stand) cc.Move((dir * speed + Vector3.up * vy) * Time.deltaTime);
    }

    void LateUpdate()
    {
        yaw += Pad.look.x;
        pitch = Mathf.Clamp(pitch - Pad.look.y, 5, 75);
        var car = Game.I.driving;
        if (car != null) yaw = Mathf.LerpAngle(yaw, car.transform.eulerAngles.y, 3 * Time.deltaTime);
        float max = car != null ? 7f : kCamDist;
        var pivot = transform.position + Vector3.up * 1.6f;
        var back = Quaternion.Euler(pitch, yaw, 0) * Vector3.back;
        float dist = max;
        foreach (var hit in Physics.SphereCastAll(pivot, .2f, back, max, ~0, QueryTriggerInteraction.Ignore))
            if (hit.collider.transform != transform && (car == null || hit.collider.transform != car.transform) && hit.distance > 0) dist = Mathf.Min(dist, hit.distance);
        cam.transform.position = pivot + back * dist;
        cam.transform.LookAt(pivot);
    }
}
