using UnityEngine;

// arcade car: no Rigidbody, box casts for collision
public class Vehicle : MonoBehaviour
{
    const float kMaxSpeed = 14f, kMaxReverse = 4f, kAccel = 7f, kBrake = 18f, kDrag = 2.5f, kTurn = 75f;
    static readonly Vector3 Half = new Vector3(.92f, .45f, 2.02f);
    public float speed;
    Spot spot;
    AudioSource engine;

    public static Vehicle Create(Game g, Vector3 pos, Color color, bool taxi)
    {
        var t = new GameObject(taxi ? "PlayerTaxi" : "FamilyCar").transform;
        t.position = pos;
        var prefab = taxi ? Resources.Load<GameObject>("Models/taxi") : null;
        if (prefab != null) Instantiate(prefab, t, false);
        else
        {
            World.Prim(PrimitiveType.Cube, t, new Vector3(0, .65f, 0), new Vector3(1.8f, .6f, 4), color, false);
            World.Prim(PrimitiveType.Cube, t, new Vector3(0, 1.15f, -.2f), new Vector3(1.6f, .55f, 2), color, false);
            if (taxi) World.Prim(PrimitiveType.Cube, t, new Vector3(0, 1.52f, -.2f), new Vector3(.5f, .18f, .2f), Color.white, false);
            foreach (var x in new[] { -.88f, .88f })
                foreach (var z in new[] { -1.3f, 1.35f })
                    World.Prim(PrimitiveType.Sphere, t, new Vector3(x, .36f, z), new Vector3(.3f, .72f, .72f), Color.black, false);
        }
        var col = t.gameObject.AddComponent<BoxCollider>();
        col.center = new Vector3(0, .8f, 0);
        col.size = new Vector3(1.8f, 1.4f, 4);
        var v = t.gameObject.AddComponent<Vehicle>();
        v.spot = new Spot { label = taxi ? "اركب الطاكسي" : "اركب السيارة", act = v.Enter };
        g.spots.Add(v.spot);
        v.engine = t.gameObject.AddComponent<AudioSource>();
        v.engine.clip = Sfx.Engine;
        v.engine.loop = true;
        v.engine.volume = .25f;
        return v;
    }

    public void Place(Vector3 pos, float yaw)
    {
        speed = 0;
        transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        Physics.SyncTransforms();
    }

    public Vector3 ExitPoint
    {
        get
        {
            foreach (var side in new[] { -1.7f, 1.7f })
            {
                var p = transform.position + transform.right * side;
                if (!Physics.CheckCapsule(p + Vector3.up * .5f, p + Vector3.up * 1.5f, .3f)) return p + Vector3.up * .1f;
            }
            return transform.position + Vector3.up * 2f;
        }
    }

    void Enter()
    {
        Game.I.driving = this;
        Game.I.player.SetDriving(true);
        engine.Play();
    }

    public void Leave()
    {
        if (Mathf.Abs(speed) > 1.5f) return;
        var exit = ExitPoint;
        Release();
        Game.I.player.Warp(exit);
    }

    public void Release()
    {
        speed = 0;
        engine.Stop();
        Game.I.driving = null;
        Game.I.player.SetDriving(false);
    }

    void Update()
    {
        spot.pos = transform.position - transform.right * 1.6f;
        if (Game.I.driving != this) return;
        float dt = Time.deltaTime;
        var input = Game.I.lines.Count == 0 ? Pad.move : Vector2.zero;
        if (Pad.brake) speed = Mathf.MoveTowards(speed, 0, kBrake * dt);
        else if (Mathf.Abs(input.y) > .15f)
        {
            float target = input.y * (input.y > 0 ? kMaxSpeed : kMaxReverse);
            speed = Mathf.MoveTowards(speed, target, (speed * input.y < 0 ? kBrake : kAccel) * dt);
        }
        else speed = Mathf.MoveTowards(speed, 0, kDrag * dt);

        var turned = transform.rotation * Quaternion.Euler(0, input.x * kTurn * Mathf.Clamp(speed / 4f, -1, 1) * dt, 0);
        if (Free(turned)) transform.rotation = turned;

        float step = speed * dt;
        var dir = transform.forward * Mathf.Sign(step);
        if (Physics.BoxCast(transform.position + Vector3.up * .9f, Half, dir, transform.rotation,
                            Mathf.Abs(step) + .05f, ~0, QueryTriggerInteraction.Ignore))
            speed = 0;
        else transform.position += dir * Mathf.Abs(step);
        Game.I.player.transform.position = transform.position;
        engine.pitch = .7f + Mathf.Abs(speed) / kMaxSpeed;
    }

    bool Free(Quaternion rot)
    {
        foreach (var c in Physics.OverlapBox(transform.position + Vector3.up * .9f, Half, rot, ~0, QueryTriggerInteraction.Ignore))
            if (c.transform != transform && c.transform != Game.I.player.transform && c.GetComponent<Mover>() == null) return false;
        return true;
    }
}
