using UnityEngine;

// generated sounds, no audio files needed
public static class Sfx
{
    const int kRate = 22050;
    static AudioClip engine, coin, step;
    static AudioSource source;

    public static AudioClip Engine => engine ? engine : engine = Make("engine", 1f, t => (t * 55 % 1f - .5f) * .5f + Mathf.Sin(t * 6.2832f * 110) * .2f);
    public static AudioClip Coin => coin ? coin : coin = Make("coin", .25f, t => Mathf.Sin(t * 6.2832f * (t < .08f ? 988 : 1319)) * (1 - t * 4) * .5f);
    public static AudioClip Step => step ? step : step = Make("step", .07f, t => (Mathf.PerlinNoise(t * 900, 0) - .5f) * (1 - t / .07f));

    static AudioClip Make(string name, float seconds, System.Func<float, float> wave)
    {
        var data = new float[(int)(kRate * seconds)];
        for (int i = 0; i < data.Length; i++) data[i] = wave((float)i / kRate);
        var clip = AudioClip.Create(name, data.Length, 1, kRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static void Play(AudioClip clip)
    {
        if (source == null) source = new GameObject("Sfx").AddComponent<AudioSource>();
        source.PlayOneShot(clip);
    }
}

public class Weather : MonoBehaviour
{
    const int kDrops = 90;
    const float kFall = 14f, kArea = 24f, kHeight = 10f;
    readonly Transform[] drops = new Transform[kDrops];
    public bool raining;
    float next = 120;

    void Start()
    {
        for (int i = 0; i < kDrops; i++)
            drops[i] = World.Prim(PrimitiveType.Cube, transform, Vector3.zero, new Vector3(.02f, .5f, .02f), new Color(.7f, .8f, 1), false).transform;
    }

    void Update()
    {
        var g = Game.I;
        if (g.playing && (next -= Time.deltaTime) <= 0)
        {
            raining = !raining;
            next = raining ? Random.Range(40f, 90f) : Random.Range(120f, 300f);
        }
        var centre = g.player.transform.position;
        foreach (var d in drops)
        {
            bool show = raining && g.data.outside;
            d.gameObject.SetActive(show);
            if (!show) continue;
            d.position += Vector3.down * kFall * Time.deltaTime;
            if (d.position.y < 0 || Mathf.Abs(d.position.x - centre.x) > kArea / 2 || Mathf.Abs(d.position.z - centre.z) > kArea / 2)
                d.position = centre + new Vector3(Random.Range(-.5f, .5f) * kArea, Random.Range(1f, kHeight), Random.Range(-.5f, .5f) * kArea);
        }
        var cam = Camera.main;
        if (cam == null) return;
        float day = Mathf.Clamp01(Mathf.Sin((g.data.hour - 6) / 14f * Mathf.PI));
        var sky = Color.Lerp(new Color(.04f, .06f, .13f), new Color(.5f, .72f, .92f), day);
        cam.backgroundColor = raining ? Color.Lerp(sky, Color.grey, .7f) : sky;
    }
}
