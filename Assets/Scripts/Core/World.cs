using UnityEngine;

public static class World
{
    public static readonly Vector3 HomeSpawn = new Vector3(0.5f, 0.1f, -4.5f);
    public static readonly Vector3 StreetSpawn = new Vector3(200f, 0.1f, 0f);

    static Material baseMat;
    static readonly Color Wall = new Color(.92f, .87f, .76f), Wood = new Color(.42f, .26f, .14f),
        White = new Color(.93f, .93f, .93f), Red = new Color(.55f, .12f, .12f), Blue = new Color(.1f, .25f, .6f),
        Green = new Color(.15f, .45f, .2f), Grey = new Color(.45f, .45f, .47f), Dark = new Color(.08f, .08f, .09f),
        Skin = new Color(.76f, .55f, .41f), Yellow = new Color(1f, .78f, 0f);

    public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color, bool solid = true)
    {
        var g = GameObject.CreatePrimitive(type);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (baseMat == null)
        {
            baseMat = Resources.Load<Material>("Base");
            if (baseMat == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (sh != null) baseMat = new Material(sh);
            }
        }
        var r = g.GetComponent<Renderer>();
        if (baseMat != null) r.sharedMaterial = baseMat;
        var block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", color);
        block.SetColor("_Color", color);
        r.SetPropertyBlock(block);
        if (!solid) Object.Destroy(g.GetComponent<Collider>());
        return g;
    }

    static GameObject Box(Transform p, float x, float y, float z, float w, float h, float d, Color c, bool solid = true)
        => Prim(PrimitiveType.Cube, p, new Vector3(x, y, z), new Vector3(w, h, d), c, solid);

    // Blender FBX if present, otherwise a box of the same footprint
    static void Model(Transform p, string name, Vector3 pos, Vector3 size, Color fallback)
    {
        var prefab = Resources.Load<GameObject>("Models/" + name);
        if (prefab == null) { Box(p, pos.x, size.y / 2, pos.z, size.x, size.y, size.z, fallback); return; }
        var holder = new GameObject(name);
        holder.transform.SetParent(p, false);
        holder.transform.localPosition = pos;
        Object.Instantiate(prefab, holder.transform, false);
        var col = holder.AddComponent<BoxCollider>();
        col.size = size;
        col.center = new Vector3(0, size.y / 2, 0);
    }

    // straight axis-aligned wall, optional 1.6 m doorway in the middle
    static void Line(Transform p, float x1, float z1, float x2, float z2, bool door, float h = 2.6f)
    {
        var a = new Vector3(x1, 0, z1); var b = new Vector3(x2, 0, z2);
        var dir = (b - a).normalized;
        var mid = (a + b) / 2;
        if (door) { Seg(p, a, mid - dir * .8f, h); Seg(p, mid + dir * .8f, b, h); }
        else Seg(p, a, b, h);
    }

    static void Seg(Transform p, Vector3 a, Vector3 b, float h)
    {
        var m = (a + b) / 2;
        Box(p, m.x, h / 2, m.z, Mathf.Abs(b.x - a.x) + .15f, h, Mathf.Abs(b.z - a.z) + .15f, Wall);
    }

    public static Rig Person(Transform p, Vector3 pos, Color top, Color legs, Color head, bool robe = false, string model = null)
    {
        var root = new GameObject("Person").transform;
        root.SetParent(p, false);
        root.localPosition = pos;
        var rig = root.gameObject.AddComponent<Rig>();
        var prefab = model == null ? null : Resources.Load<GameObject>("Models/" + model);
        if (prefab != null)
        {
            var m = new GameObject("Body").transform;
            m.SetParent(root, false);
            Object.Instantiate(prefab, m, false);
            rig.Bind(m);
            return rig;
        }
        var body = new GameObject("Body").transform;
        body.SetParent(root, false);
        Box(body, 0, 1.15f, 0, .46f, .62f, .26f, top, false);
        if (robe) Box(body, 0, .55f, 0, .48f, .75f, .3f, top, false);
        Prim(PrimitiveType.Sphere, body, new Vector3(0, 1.64f, 0), Vector3.one * .28f, Skin, false);
        Prim(PrimitiveType.Sphere, body, new Vector3(0, 1.73f, -.02f), new Vector3(.31f, .19f, .31f), head, false);
        for (int s = -1; s <= 1; s += 2)
        {
            var side = s < 0 ? "L" : "R";
            var leg = new GameObject("Leg" + side).transform; leg.SetParent(body, false); leg.localPosition = new Vector3(.12f * s, .85f, 0);
            Box(leg, 0, -.4f, 0, .17f, .8f, .2f, legs, false);
            Box(leg, 0, -.81f, .05f, .18f, .09f, .3f, White, false);
            var arm = new GameObject("Arm" + side).transform; arm.SetParent(body, false); arm.localPosition = new Vector3(.31f * s, 1.43f, 0);
            Box(arm, 0, -.29f, 0, .13f, .6f, .15f, top, false);
        }
        rig.Bind(body);
        return rig;
    }

    static void Add(Game g, float x, float z, string label, System.Action act)
        => g.spots.Add(new Spot { pos = new Vector3(x, 0, z), label = label, act = act });

    public static void Build(Game g)
    {
        Home(g, new GameObject("Apartment").transform);
        Street(g, new GameObject("Bejaia").transform);
    }

    static void Home(Game g, Transform h)
    {
        Box(h, 0, -.1f, 0, 14, .2f, 12, new Color(.72f, .62f, .5f));
        Line(h, -7, -6, 7, -6, false); Line(h, -7, -6, -7, 6, false); Line(h, 7, -6, 7, 0, false);
        Line(h, -7, 6, 3, 6, false); Line(h, 3, 6, 7, 6, false, 1f); Line(h, 7, 0, 7, 6, false, 1f);
        Line(h, -7, 0, -3, 0, true); Line(h, -3, 0, -2, 0, false); Line(h, -2, 0, 3, 0, true); Line(h, 3, 0, 7, 0, true);
        Line(h, -2, -6, -2, 0, true); Line(h, 3, -6, 3, 0, true);
        Line(h, -3, 0, -3, 6, true); Line(h, 3, 0, 3, 6, true);

        // Fatih's room
        Model(h, "bed", new Vector3(-6, 0, -3), new Vector3(1.3f, .5f, 2.2f), Blue);
        Box(h, -3, .4f, -5.5f, 1.4f, .8f, .5f, Wood); Box(h, -3, 1.05f, -5.5f, .8f, .5f, .06f, Dark);
        Add(g, -5.3f, -3, "الفراش", g.Bed);
        // living room
        Box(h, .5f, .02f, -2.8f, 3, .02f, 2.4f, Red, false);
        Model(h, "sofa", new Vector3(-1.2f, 0, -2.8f), new Vector3(.9f, .8f, 2.4f), Red);
        Model(h, "table", new Vector3(.5f, 0, -2.8f), new Vector3(.8f, .45f, 1.2f), Wood);
        Box(h, 2.6f, .3f, -2.8f, .5f, .6f, 1.6f, Wood); Box(h, 2.6f, 1f, -2.8f, .08f, .7f, 1.2f, Dark);
        Box(h, .5f, 1.1f, -5.85f, 1.2f, 2.2f, .1f, Wood);
        Person(h, new Vector3(.4f, 0, -1.2f), Grey, Grey, Dark, true).FaceTo(180);
        Add(g, .4f, -1.6f, "بابا", g.Father);
        Add(g, .5f, -5.3f, "أخرج", () => g.Door(true));
        // parents' room
        Model(h, "bed", new Vector3(5.8f, 0, -3.5f), new Vector3(1.3f, .5f, 2.2f), Green);
        Box(h, 5, 1, -5.6f, 2, 2, .6f, Wood);
        // kitchen
        Model(h, "fridge", new Vector3(-2.4f, 0, 5.4f), new Vector3(.8f, 1.8f, .7f), White);
        Box(h, .8f, .45f, 5.6f, 3.6f, .9f, .6f, Wood); Box(h, .8f, .92f, 5.6f, 3.6f, .05f, .65f, Grey);
        Model(h, "table", new Vector3(.5f, 0, 3), new Vector3(.8f, .45f, 1.2f), White);
        Person(h, new Vector3(1.9f, 0, 4.6f), new Color(.75f, .4f, .5f), Grey, White, true).FaceTo(220);
        Add(g, 1.6f, 4.2f, "يما", g.Mother);
        Add(g, .5f, 2.2f, "طاولة الفطور", g.Table);
        Add(g, -2.2f, 4.6f, "الثلاجة", g.Fridge);
        // bathroom
        Box(h, -6.5f, .25f, 5.2f, .5f, .5f, .7f, White); Box(h, -4.5f, .8f, 5.7f, .7f, .15f, .45f, White);
        Box(h, -6.3f, .05f, 1.3f, 1.2f, .1f, 1.2f, Blue);
        // balcony
        Box(h, 5.5f, .4f, 4.5f, .6f, .8f, .6f, Wood); Prim(PrimitiveType.Sphere, h, new Vector3(5.5f, 1.05f, 4.5f), Vector3.one * .6f, Green);
    }

    static void Street(Game g, Transform s)
    {
        Box(s, 206, -.1f, 30, 30, .2f, 100, new Color(.6f, .57f, .53f));
        Box(s, 208, .01f, 30, 8, .02f, 100, Dark, false);
        for (int z = -16; z < 78; z += 5) Box(s, 208, .03f, z, .15f, .01f, 2, White, false);
        Box(s, 260, -.6f, 110, 76, .2f, 360, new Color(.05f, .4f, .65f), false);
        // edges of the playable area
        Line(s, 191, -20, 221, -20, false, 1f); Line(s, 191, 240, 221, 240, false, 1f);
        Line(s, 221, -20, 221, 240, false, 1f); Line(s, 191, -20, 191, 240, false, 1f);
        // Gouraya backdrop
        var hills = new[] { new Vector4(135, 150, 90, 55), new Vector4(150, 225, 70, 40), new Vector4(120, 60, 80, 35) };
        foreach (var m in hills) Prim(PrimitiveType.Sphere, s, new Vector3(m.x, 0, m.y), new Vector3(m.z, m.w, m.z), Green, false);

        Box(s, 206, -.1f, 160, 30, .2f, 160, new Color(.6f, .57f, .53f));
        Box(s, 208, .01f, 160, 8, .02f, 160, Dark, false);
        // port: containers, crane, boats
        for (int i = 0; i < 5; i++)
        {
            Box(s, 217, 1.2f, 92 + i * 7, 3, 2.4f, 5, i % 2 == 0 ? Red : Blue);
            Box(s, 227, 0, 90 + i * 9, 3, 1, 6, White, false);
        }
        Box(s, 219, 6, 130, .8f, 12, .8f, Yellow); Box(s, 224, 12, 130, 12, .6f, .6f, Yellow, false);
        Person(s, new Vector3(199, 0, 115), Blue, Dark, Grey).FaceTo(90);
        Add(g, 200, 115, "عمي الطاهر - الميناء", g.Fisher);
        // Tichy: sand and umbrellas
        Box(s, 197, .02f, 205, 12, .03f, 60, new Color(.93f, .82f, .55f), false);
        for (int i = 0; i < 6; i++)
        {
            float z = 180 + i * 10;
            Box(s, 195, 1, z, .08f, 2, .08f, Wood);
            Prim(PrimitiveType.Sphere, s, new Vector3(195, 2.1f, z), new Vector3(2.4f, .5f, 2.4f), i % 2 == 0 ? Red : Blue, false);
        }
        Person(s, new Vector3(199, 0, 200), Dark, Blue, Dark).FaceTo(90);
        Add(g, 200, 200, "سليم - تيشي", g.Friend);

        for (int i = 0; i < 10; i++)
        {
            float z = -14 + i * 10, h = 8 + (i * 7 % 3) * 3;
            Box(s, 193, h / 2, z, 4, h, 8.5f, i % 2 == 0 ? Wall : White);
            Box(s, 193, h + .2f, z, 4.4f, .4f, 8.9f, new Color(.7f, .35f, .2f), false);
            for (float y = 4; y < h; y += 3)
                for (int w = -1; w <= 1; w++) Box(s, 195.05f, y, z + w * 2.6f, .1f, 1.3f, 1.1f, Blue, false);
            Model(s, "palm", new Vector3(202.8f, 0, z + 5), new Vector3(.4f, 4, .4f), Wood);
        }

        string[] names = { "حانوت المواد الغذائية", "القهوة", "المخبزة" };
        string[] answers = {
            "مول الحانوت: والله ما كاين ضرك، دور من بعد.",
            "القهواجي: خلي نومروك، نعيطولك.",
            "الخباز: أرواح غدوة الصباح نجربوك." };
        for (int i = 0; i < 3; i++)
        {
            int id = i;
            float z = 6 + i * 20;
            var c = i == 0 ? Blue : i == 1 ? Green : Red;
            Box(s, 195.1f, 1.2f, z, .15f, 2.4f, 2.4f, Dark, false);
            Box(s, 195.7f, 2.7f, z, 1.4f, .25f, 4, c, false);
            Person(s, new Vector3(195.8f, 0, z - 1.4f), c, Dark, Dark).FaceTo(90);
            Add(g, 196.5f, z, names[i], () => g.Shop(id, answers[id]));
        }

        Box(s, 195.1f, 1.2f, -4, .15f, 2.4f, 1.6f, Wood, false);
        Add(g, 196.2f, -4, "الدار", () => g.Door(false));

        for (int i = 0; i < 4; i++)
        {
            var car = new GameObject("Taxi").transform;
            car.SetParent(s, false);
            var prefab = Resources.Load<GameObject>("Models/taxi");
            if (prefab != null) Object.Instantiate(prefab, car, false);
            else { Box(car, 0, .6f, 0, 1.8f, .6f, 4, Yellow, false); Box(car, 0, 1.15f, -.2f, 1.6f, .55f, 2, Yellow, false); }
            var col = car.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0, .8f, 0); col.size = new Vector3(1.8f, 1.4f, 4);
            var mover = car.gameObject.AddComponent<Mover>();
            bool north = i % 2 == 0;
            mover.Setup(new Vector3(north ? 210 : 206, 0, north ? -17 : 237), new Vector3(north ? 210 : 206, 0, north ? 237 : -17), 7, i * .25f);
        }
        for (int i = 0; i < 6; i++)
        {
            var ped = Person(s, Vector3.zero, i % 2 == 0 ? Dark : Grey, Blue, Dark);
            float x = 198 + i % 3 * 1.3f;
            ped.gameObject.AddComponent<Mover>().Setup(new Vector3(x, 0, -17), new Vector3(x, 0, 76), 1.3f, i / 6f);
            ped.speed = 1.3f;
        }
    }
}

public class Mover : MonoBehaviour
{
    const float kStopDistance = 6f;
    Vector3 a, b;
    float speed, t;

    public void Setup(Vector3 from, Vector3 to, float s, float phase)
    {
        a = from; b = to; speed = s; t = phase;
        transform.position = Vector3.Lerp(a, b, t);
        transform.rotation = Quaternion.LookRotation(b - a);
    }

    void Update()
    {
        var to = Game.I.player.transform.position - transform.position;
        if (to.magnitude < kStopDistance && Vector3.Dot(to.normalized, transform.forward) > .7f) return;
        t = (t + speed * Time.deltaTime / Vector3.Distance(a, b)) % 1f;
        transform.position = Vector3.Lerp(a, b, t);
    }
}
