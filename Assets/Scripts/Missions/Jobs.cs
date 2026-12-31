using UnityEngine;

// taxi shift: pick a passenger up, drop them off, get paid in dinars
public class Jobs : MonoBehaviour
{
    const int kBaseFare = 100;
    const float kDinarPerMetre = 2f, kArrive = 6f;
    static readonly Vector3[] Stops =
    {
        new Vector3(204, 0, 12), new Vector3(208, 0, 46), new Vector3(204, 0, 70),
        new Vector3(208, 0, 105), new Vector3(204, 0, 150), new Vector3(208, 0, 210)
    };

    public bool active;
    public Vector3 target;
    GameObject beacon;
    bool carrying;
    int index;
    Vector3 from;

    void Start()
    {
        beacon = World.Prim(PrimitiveType.Cylinder, transform, Vector3.zero, new Vector3(1.2f, 4, 1.2f), Color.yellow, false);
        Pick(0);
    }

    void Pick(int i)
    {
        index = i % Stops.Length;
        target = Stops[index];
    }

    public void Cancel() { carrying = false; Pick(0); }

    void Update()
    {
        var g = Game.I;
        active = g.playing && g.data.step >= 7 && g.driving == g.taxi;
        beacon.SetActive(active);
        if (!active) return;
        beacon.transform.position = target + Vector3.up * 4;
        var d = g.taxi.transform.position - target; d.y = 0;
        if (d.magnitude > kArrive || Mathf.Abs(g.taxi.speed) > 1f || g.lines.Count > 0) return;
        if (!carrying)
        {
            carrying = true;
            from = target;
            Pick(index + 2 + g.data.fares % 2);
            g.Say(null, "الزبون: سلام خويا، وصلني للبلاصة الصفرا.");
            return;
        }
        carrying = false;
        int pay = kBaseFare + Mathf.RoundToInt(Vector3.Distance(from, target) * kDinarPerMetre);
        g.data.money += pay;
        g.data.fares++;
        Sfx.Play(Sfx.Coin);
        g.Say(() => { if (g.data.fares >= 3) g.Advance(7); }, "الزبون: يعطيك الصحة، هاك " + pay + " دج.");
        Pick(index + 1);
    }
}
