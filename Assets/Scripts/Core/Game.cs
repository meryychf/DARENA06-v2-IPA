using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int step, money = 12850, shops;
    public float hunger = 40, thirst = 50, energy = 80, health = 100, hour = 7;
    public bool outside;
    public int fares, bank;
    public Vector3 car = new Vector3(204, 0, -8);
    public float carYaw;
    public Vector3 pos = new Vector3(-5.2f, 0.1f, -3f);
}

public class Spot
{
    public Vector3 pos;
    public string label;
    public Action act;
}

public class Game : MonoBehaviour
{
    const string kSaveKey = "darena06";
    const float kGameMinutesPerSecond = 1f;
    const int kShopPrice = 50;

    public static Game I;
    public SaveData data = new SaveData();
    public readonly List<Spot> spots = new List<Spot>();
    public readonly Queue<string> lines = new Queue<string>();
    public Player player;
    public bool playing;
    public Vehicle taxi, driving;
    public Jobs jobs;
    Vehicle family;
    Light sun;
    Action afterTalk;
    float saveTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("Game").AddComponent<Game>();

    void Awake()
    {
        I = this;
        Application.targetFrameRate = 60;
        QualitySettings.shadowDistance = 35;
        sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Hard;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        World.Build(this);
        player = Player.Create();
        taxi = Vehicle.Create(this, data.car, new Color(1f, .78f, 0), true);
        family = Vehicle.Create(this, new Vector3(204, 0, 30), Color.white, false);
        jobs = gameObject.AddComponent<Jobs>();
        gameObject.AddComponent<Weather>();
        gameObject.AddComponent<HUD>();
    }

    public static bool HasSave => PlayerPrefs.HasKey(kSaveKey);

    public void Begin(bool load)
    {
        if (driving != null) driving.Release();
        data = new SaveData();
        if (load && HasSave) JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(kSaveKey), data);
        taxi.Place(data.car, data.carYaw);
        family.Place(new Vector3(204, 0, 30), 0);
        jobs.Cancel();
        lines.Clear();
        afterTalk = null;
        player.Warp(data.pos);
        player.rig.pose = data.step == 0 ? Pose.Lie : Pose.Stand;
        playing = true;
        if (data.step == 0) Say(null, "فاتح: صباح الخير... لازم نوض.");
    }

    public void Save()
    {
        if (!playing) return;
        data.pos = driving != null ? driving.ExitPoint : player.transform.position;
        data.car = taxi.transform.position;
        data.carYaw = taxi.transform.eulerAngles.y;
        PlayerPrefs.SetString(kSaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() => Save();

    public void Say(Action then, params string[] text)
    {
        foreach (var t in text) lines.Enqueue(t);
        afterTalk = then;
    }

    public void NextLine()
    {
        if (lines.Count == 0) return;
        lines.Dequeue();
        if (lines.Count > 0) return;
        var a = afterTalk; afterTalk = null; a?.Invoke();
    }

    public void Advance(int from) { if (data.step == from) { data.step++; Save(); } }

    public string Objective
    {
        get
        {
            switch (data.step)
            {
                case 0: return "نوض من الفراش";
                case 1: return "أهدر مع يماك في الكوزينة";
                case 2: return "أفطر مع والديك";
                case 3: return "أهدر مع باباك في الصالون";
                case 4: return "أخرج من الدار";
                case 5: return "حوس على خدمة في الحوانت " + Bits(data.shops) + "/3";
                case 6: return "القهواجي عيطلك، روح للقهوة";
                case 7: return "اركب الطاكسي ووصل الزبائن " + Mathf.Min(data.fares, 3) + "/3";
                case 8: return "رجع للدار وفرح يماك";
                case 9: return "لاقي صاحبك سليم في تيشي";
                case 10: return "روح للميناء عند عمي الطاهر";
                default: return "الفصل الأول كمل. عيش حياتك";
            }
        }
    }

    static int Bits(int v) => (v & 1) + ((v >> 1) & 1) + ((v >> 2) & 1);

    public void Bed()
    {
        if (data.step == 0) { player.rig.pose = Pose.Stand; Advance(0); return; }
        data.energy = 100;
        data.hour = 7;
        Say(null, "رقدت مليح. صباح جديد.");
    }

    public void Mother()
    {
        if (data.step == 8) Say(() => Advance(8), "يما: ربي يبارك وليدي، أول خلصة!", "فاتح: هذي غير البداية يما.");
        else if (data.step == 1) Say(() => Advance(1), "يما: صباح الخير وليدي، رقدت مليح؟", "فاتح: الحمد لله يما.", "يما: الفطور واجد، أرواح تفطر.");
        else Say(null, "يما: رد بالك على روحك.");
    }

    public void Table()
    {
        if (data.step < 2) { Say(null, "مزال ما وجدش الفطور."); return; }
        player.rig.pose = Pose.Sit;
        data.hunger = 100; data.thirst = 100;
        Say(() => { player.rig.pose = Pose.Stand; Advance(2); }, "يما: كول الكسرة والزيت، صحة.", "فاتح: يعطيك الصحة يما.");
    }

    public void Father()
    {
        if (data.step == 3) Say(() => Advance(3), "بابا: يا فاتح، لازم تحوس على خدمة.", "فاتح: اليوم نروح نسقسي في الحوانت.", "بابا: إن شاء الله ربي يوفقك يا ولدي.");
        else Say(null, "بابا: واش راك يا ولدي؟");
    }

    public void Door(bool goOut)
    {
        if (goOut && data.step < 4) { Say(null, "مزال ما تخرجش، كمل شغلك في الدار."); return; }
        data.outside = goOut;
        player.Warp(goOut ? World.StreetSpawn : World.HomeSpawn);
        if (goOut) Advance(4);
        Save();
    }

    public void Friend()
    {
        if (data.step == 9) Say(() => Advance(9), "سليم: وين راك يا خو؟ سمعت وليت طاكسيور!", "فاتح: شوية شوية.", "سليم: عمي الطاهر في الميناء يحوس عليك.");
        else Say(null, "سليم: البحر اليوم شباب.");
    }

    public void Fisher()
    {
        if (data.step == 10) Say(() => { data.money += 1000; Sfx.Play(Sfx.Coin); Advance(10); }, "عمي الطاهر: باباك صاحبي من زمان.", "عمي الطاهر: هاك 1000 دج، وارجعلي كي تحتاج خدمة.");
        else Say(null, "عمي الطاهر: الصبر يا وليدي، كيما في الصيد.");
    }

    public string Message
    {
        get
        {
            if (data.step >= 11) return "يما: ما تبطاش، العشا سخون.";
            if (data.step >= 9) return "سليم: راني في تيشي، أرواح.";
            if (data.step >= 6) return "القهواجي: عندي ليك خدمة.";
            return "يما: رد بالك على روحك.";
        }
    }

    public void Bank(int amount)
    {
        if (amount > 0 ? data.money < amount : data.bank < -amount) return;
        data.money -= amount;
        data.bank += amount;
        Save();
    }

    public void Fridge() { data.thirst = 100; Say(null, "شربت ما بارد."); }

    public void Shop(int id, string answer)
    {
        if (data.step == 6 && id == 1)
            Say(() => Advance(6), "القهواجي: عندي طاكسي واقف برا، تخدم عليه؟", "فاتح: إيه، ربي يعيشك.");
        else if (data.step == 5)
        {
            data.shops |= 1 << id;
            Say(() => { if (Bits(data.shops) == 3) Advance(5); }, "فاتح: السلام عليكم، كاين خدمة؟", answer);
        }
        else if (data.money >= kShopPrice)
        {
            data.money -= kShopPrice;
            data.hunger = Mathf.Min(100, data.hunger + 25);
            data.thirst = Mathf.Min(100, data.thirst + 25);
            Say(null, "شريت خبز وما بـ 50 دج.");
        }
        else Say(null, "ما عندكش دراهم.");
    }

    void Update()
    {
        float t = Time.deltaTime;
        if (playing)
        {
            data.hour = (data.hour + t * kGameMinutesPerSecond / 60f) % 24f;
            data.hunger = Mathf.Max(0, data.hunger - t * 0.12f);
            data.thirst = Mathf.Max(0, data.thirst - t * 0.18f);
            data.energy = Mathf.Max(0, data.energy - t * 0.06f);
            if (data.hunger <= 0 || data.thirst <= 0) data.health = Mathf.Max(10, data.health - t);
            else data.health = Mathf.Min(100, data.health + t * 0.5f);
            if ((saveTimer += t) > 15) { saveTimer = 0; Save(); }
        }
        float day = Mathf.Clamp01(Mathf.Sin((data.hour - 6) / 14f * Mathf.PI));
        sun.transform.rotation = Quaternion.Euler(20 + 50 * day, data.hour * 15, 0);
        sun.intensity = 0.15f + day;
        RenderSettings.ambientLight = Color.Lerp(new Color(.18f, .2f, .3f), new Color(.6f, .6f, .62f), day);
    }
}
