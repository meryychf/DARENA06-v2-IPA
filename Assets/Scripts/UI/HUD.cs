using UnityEngine;

public static class Pad
{
    public static Vector2 move, look;
    public static bool run, jump, brake;
}

public class HUD : MonoBehaviour
{
    const float kRefHeight = 720f, kStick = 90f, kLookSpeed = .2f, kReach = 1.6f;
    int moveId = -99, lookId = -99;
    Vector2 origin, knob, lastMouse;
    Spot near;
    GUIStyle text;
    bool phone;

    float S => Screen.height / kRefHeight;
    float W => Screen.width / S;
    Rect Act => new Rect(W - 210, 560, 120, 100);
    Rect Run => new Rect(W - 350, 590, 120, 80);
    Rect Jump => new Rect(W - 210, 440, 120, 90);
    Rect PhoneBtn => new Rect(W - 350, 490, 120, 80);
    Rect Row(int i) => new Rect(W / 2 - 250, 120 + i * 68, 500, 58);
    Rect NewBtn => new Rect(W / 2 - 160, 340, 320, 80);
    Rect LoadBtn => new Rect(W / 2 - 160, 440, 320, 80);

    void Update()
    {
        Pad.look = Vector2.zero; Pad.jump = false; Pad.run = false; Pad.brake = false; Pad.move = Vector2.zero;
        foreach (var t in Input.touches)
        {
            Pointer(t.fingerId, t.position, t.phase == TouchPhase.Began,
                    t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled, t.deltaPosition);
        }
        if (!Application.isMobilePlatform)
        {
            Vector2 m = Input.mousePosition;
            if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
                Pointer(-1, m, Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0), m - lastMouse);
            lastMouse = m;
            var k = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (k != Vector2.zero) Pad.move = k.normalized;
            Pad.run |= Input.GetKey(KeyCode.LeftShift);
            Pad.jump |= Input.GetKeyDown(KeyCode.Space);
            Pad.brake |= Game.I.driving != null && Input.GetKey(KeyCode.Space);
            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }
        if (moveId != -99) Pad.move = Vector2.ClampMagnitude((knob - origin) / kStick, 1);

        var g = Game.I;
        near = null;
        float best = kReach;
        foreach (var s in g.spots)
        {
            var d = s.pos - g.player.transform.position; d.y = 0;
            if (d.magnitude < best) { best = d.magnitude; near = s; }
        }
    }

    void Interact()
    {
        var g = Game.I;
        if (!g.playing) return;
        if (g.lines.Count > 0) g.NextLine();
        else if (g.driving != null) g.driving.Leave();
        else if (near != null) near.act();
    }

    void Pointer(int id, Vector2 screen, bool began, bool ended, Vector2 delta)
    {
        var p = new Vector2(screen.x, Screen.height - screen.y) / S;
        var g = Game.I;
        if (ended)
        {
            if (id == moveId) moveId = -99;
            if (id == lookId) lookId = -99;
            return;
        }
        if (!g.playing)
        {
            if (began && NewBtn.Contains(p)) g.Begin(false);
            else if (began && LoadBtn.Contains(p) && Game.HasSave) g.Begin(true);
            return;
        }
        if (g.lines.Count > 0) { if (began) g.NextLine(); return; }
        if (phone)
        {
            if (!began) return;
            if (Row(2).Contains(p)) g.Bank(500);
            else if (Row(3).Contains(p)) g.Bank(-500);
            else if (Row(4).Contains(p)) g.Save();
            else if (Row(5).Contains(p)) phone = false;
            return;
        }
        if (began && PhoneBtn.Contains(p)) { phone = true; moveId = lookId = -99; return; }
        if (g.driving != null && Jump.Contains(p)) { Pad.brake = true; return; }
        if (id == moveId) { knob = p; return; }
        if (id == lookId) { Pad.look += delta / S * kLookSpeed; return; }
        if (Run.Contains(p)) { Pad.run = true; return; }
        if (!began) return;
        if (Act.Contains(p)) Interact();
        else if (Jump.Contains(p)) Pad.jump = true;
        else if (p.x < W * .4f) { moveId = id; origin = knob = p; }
        else lookId = id;
    }

    void Panel(Rect r, string s, Color bg, int size = 26, bool arabic = true)
    {
        GUI.color = bg; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
        text.fontSize = size;
        GUI.Label(r, arabic ? Arabic.Fix(s) : s, text);
    }

    void OnGUI()
    {
        if (text == null)
        {
            text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            text.normal.textColor = Color.white;
            var arabicFont = Resources.Load<Font>("ArabicFont");
            if (arabicFont != null) text.font = arabicFont;
        }
        if (Game.I == null || Game.I.player == null) return;
        GUI.matrix = Matrix4x4.Scale(new Vector3(S, S, 1));
        var g = Game.I;
        var d = g.data;
        var dark = new Color(0, 0, 0, .65f);
        if (!g.playing)
        {
            Panel(new Rect(0, 0, W, 720), "", new Color(.03f, .2f, .12f, 1));
            Panel(new Rect(W / 2 - 250, 110, 500, 100), "DARENA06", dark, 68, false);
            Panel(new Rect(W / 2 - 250, 220, 500, 60), "حياة فاتح في الجزائر", dark, 32);
            Panel(NewBtn, "لعبة جديدة", dark, 32);
            Panel(LoadBtn, "كمل اللعبة", Game.HasSave ? dark : new Color(0, 0, 0, .25f), 32);
            return;
        }
        Panel(new Rect(W / 2 - 260, 15, 520, 50), g.Objective, dark);
        Panel(new Rect(W - 290, 15, 230, 40), d.money + " دج", dark);
        Panel(new Rect(W - 290, 60, 230, 34), $"{(int)d.hour:00}:{(int)(d.hour % 1 * 60):00}", dark, 22, false);
        float[] v = { d.health, d.energy, d.hunger, d.thirst };
        string[] n = { "الصحة", "الطاقة", "الشبعة", "الما" };
        Color[] c = { Color.red, new Color(.8f, .6f, 0), new Color(.2f, .6f, .2f), new Color(.1f, .45f, .9f) };
        for (int i = 0; i < 4; i++)
        {
            Panel(new Rect(W - 290, 100 + i * 30, 230, 24), "", dark);
            Panel(new Rect(W - 290, 100 + i * 30, 2.3f * v[i], 24), "", c[i]);
            Panel(new Rect(W - 290, 100 + i * 30, 230, 24), n[i], Color.clear, 18);
        }

        if (phone)
        {
            string[] rows = { g.Objective, g.Message, "حط 500 دج في البنك", "اسحب 500 دج (الرصيد " + d.bank + ")", "احفظ اللعبة", "سكر التيليفون" };
            for (int i = 0; i < rows.Length; i++) Panel(Row(i), rows[i], new Color(0, 0, 0, .9f), 24);
            return;
        }

        // radar: interaction points, camera-up
        var map = new Rect(60, 20, 170, 170);
        Panel(map, "", dark);
        foreach (var s in g.spots)
        {
            var o = Quaternion.Euler(0, -g.player.yaw, 0) * (s.pos - g.player.transform.position);
            var q = map.center + new Vector2(o.x, -o.z) * 4;
            if (map.Contains(q)) Panel(new Rect(q.x - 5, q.y - 5, 10, 10), "", Color.yellow);
        }
        Panel(new Rect(map.center.x - 5, map.center.y - 5, 10, 10), "", Color.white);

        if (g.lines.Count > 0) { Panel(new Rect(W / 2 - 380, 560, 760, 90), g.lines.Peek(), new Color(0, 0, 0, .85f), 28); return; }
        if (g.jobs.active)
        {
            var o = Quaternion.Euler(0, -g.player.yaw, 0) * (g.jobs.target - g.player.transform.position);
            var q = map.center + Vector2.ClampMagnitude(new Vector2(o.x, -o.z) * 4, 75);
            Panel(new Rect(q.x - 8, q.y - 8, 16, 16), "", Color.red);
        }
        Panel(PhoneBtn, "هاتف", dark);
        if (g.driving == null && near != null) Panel(new Rect(W / 2 - 180, 480, 360, 55), near.label, dark);
        Panel(Act, g.driving != null ? "انزل" : "تفاعل", dark);
        Panel(Run, "جري", dark);
        Panel(Jump, g.driving != null ? "فران" : "نقز", dark);
        if (moveId != -99)
        {
            Panel(new Rect(origin.x - kStick, origin.y - kStick, kStick * 2, kStick * 2), "", new Color(1, 1, 1, .15f));
            Panel(new Rect(knob.x - 25, knob.y - 25, 50, 50), "", new Color(1, 1, 1, .6f));
        }
    }
}
