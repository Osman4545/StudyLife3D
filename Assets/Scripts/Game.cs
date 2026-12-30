using System;
using UnityEngine;

public class Game : MonoBehaviour {
    enum Screen_ { Menu, Play, Character, Stats, Tasks, Settings }
    Screen_ screen = Screen_.Menu;
    CharacterController body; Transform model; Camera cam; Light sun;
    Vector2 stickStart, stick; int stickId = -1, lookId = -1; float yaw, fall;
    Seat seat; string message = ""; bool confirmStop; AudioSource audioSrc; AudioClip beep;
    static readonly Color[] Skins = { new Color(1,.85f,.7f), new Color(.85f,.65f,.45f), new Color(.55f,.38f,.26f) };
    static readonly Color[] Colors = { new Color(.25f,.45f,.8f), new Color(.8f,.3f,.35f), new Color(.3f,.65f,.45f), new Color(.15f,.12f,.1f), new Color(.9f,.75f,.35f) };
    Profile P => Save.P;
    bool Running => P.endTicks > 0;

    [RuntimeInitializeOnLoadMethod] static void Boot() => new GameObject("Game").AddComponent<Game>();

    void Start() {
        Application.targetFrameRate = 60; Screen.sleepTimeout = SleepTimeout.NeverSleep;
        World.Build();
        cam = Camera.main;
        if (!cam) { cam = new GameObject("Cam").AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); }
        cam.clearFlags = CameraClearFlags.SolidColor;
        sun = FindObjectOfType<Light>();
        sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
        body = new GameObject("Player").AddComponent<CharacterController>();
        body.height = 1.8f; body.radius = .35f; body.center = Vector3.up * .9f; body.transform.position = new Vector3(0, .1f, -1);
        Dress();
        audioSrc = gameObject.AddComponent<AudioSource>();
        var data = new float[22050];
        for (int i = 0; i < data.Length; i++) data[i] = Mathf.Sin(i * .25f) * .4f * (1 - i / 22050f);
        beep = AudioClip.Create("beep", data.Length, 1, 44100, false); beep.SetData(data, 0);
        if (Running) { seat = World.Seats.Find(s => s.cafe == P.place); if (seat != null) Sit(seat); screen = Screen_.Play; }
    }

    void Dress() {
        if (model) Destroy(model.gameObject);
        model = new GameObject("Model").transform; model.SetParent(body.transform, false);
        World.Shape(PrimitiveType.Capsule, new Vector3(0, .75f, 0), new Vector3(.6f, .55f, .45f), Colors[P.shirt], model, false);
        World.Shape(PrimitiveType.Sphere, new Vector3(0, 1.55f, 0), Vector3.one * .5f, Skins[P.skin], model, false);
        World.Shape(PrimitiveType.Sphere, new Vector3(0, P.longHair ? 1.62f : 1.76f, -.08f), new Vector3(.54f, P.longHair ? .55f : .25f, .45f), Colors[P.hair], model, false);
    }

    void Sit(Seat s) {
        seat = s; body.enabled = false; body.transform.position = s.pos;
        model.localPosition = Vector3.down * .15f; model.localRotation = Quaternion.identity; yaw = 0;
    }
    void Stand() { body.transform.position = seat.pos + Vector3.back * .7f; body.enabled = true; model.localPosition = Vector3.zero; seat = null; }

    void Begin(bool isBreak) {
        P.onBreak = isBreak;
        P.phaseMinutes = !isBreak ? P.work : P.sessions % 4 == 0 ? P.longBreak : P.shortBreak;
        P.endTicks = DateTime.UtcNow.AddMinutes(P.phaseMinutes).Ticks; P.place = seat.cafe; message = ""; Save.Write();
    }

    void NewDay() {
        string d = DateTime.Now.ToString("yyyy-MM-dd");
        if (P.today != d) { P.today = d; P.todayCount = 0; }
    }

    void Finish() {
        P.endTicks = 0;
        if (P.onBreak) message = "Mola bitti! Derse hazır mısın?";
        else {
            NewDay();
            if (P.lastDay != P.today) P.streak = P.lastDay == DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") ? P.streak + 1 : 1;
            P.lastDay = P.today; P.sessions++; P.todayCount++; P.minutes += P.phaseMinutes;
            int coins = P.phaseMinutes + Mathf.Min(P.streak, 7);
            if (P.todayCount == 2) coins += 50;
            P.coins += coins; P.xp += P.phaseMinutes * 4;
            message = $"Tebrikler! Oturum tamamlandı.\n+{P.phaseMinutes * 4} XP, +{coins} jeton";
        }
        if (P.sound) audioSrc.PlayOneShot(beep);
        Save.Write();
    }

    void Update() {
        if (Running && DateTime.UtcNow.Ticks >= P.endTicks) Finish();
        float hour = (float)DateTime.Now.TimeOfDay.TotalHours;
        float day = Mathf.Clamp01(Mathf.Sin((hour - 6) / 14f * Mathf.PI));
        sun.transform.rotation = Quaternion.Euler(20 + 50 * day, -30, 0); sun.intensity = .25f + day;
        cam.backgroundColor = Color.Lerp(new Color(.07f,.08f,.18f), new Color(.6f,.8f,.95f), day);

        Vector2 move = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        foreach (var t in Input.touches) {
            if (t.phase == TouchPhase.Began) {
                if (t.position.x < Screen.width * .4f) { stickId = t.fingerId; stickStart = t.position; }
                else lookId = t.fingerId;
            }
            bool up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            if (t.fingerId == stickId) { stick = up ? Vector2.zero : Vector2.ClampMagnitude((t.position - stickStart) / (Screen.height * .12f), 1); if (up) stickId = -1; }
            if (t.fingerId == lookId) { yaw += t.deltaPosition.x * 180f / Screen.width; if (up) lookId = -1; }
        }
        if (stickId >= 0) move = stick;
        var p = body.transform.position;
        if (screen == Screen_.Play && seat == null) {
            var dir = Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y);
            fall = body.isGrounded ? -1 : fall - 15 * Time.deltaTime;
            body.Move((dir * 5 + Vector3.up * fall) * Time.deltaTime);
            if (dir.sqrMagnitude > .02f) model.localRotation = Quaternion.LookRotation(dir);
        }
        if (screen == Screen_.Play) {
            cam.transform.position = p + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 3.8f, -5.5f);
            cam.transform.LookAt(p + Vector3.up);
        } else {
            cam.transform.position = p + new Vector3(1.2f, 1.6f, 3.2f);
            cam.transform.LookAt(p + new Vector3(1.2f, 1, 0));
            if (seat == null) model.localRotation = Quaternion.identity;
        }
    }

    bool B(string s) => GUILayout.Button(s, GUILayout.Height(58));
    void Stepper(string label, ref int v, int max) {
        GUILayout.BeginHorizontal(); GUILayout.Label($"{label}: {v} dk");
        if (B("−")) v = Mathf.Max(1, v - 1); if (B("+")) v = Mathf.Min(max, v + 1);
        GUILayout.EndHorizontal();
    }

    void OnGUI() {
        float k = Screen.height / 720f, w = Screen.width / k;
        GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1));
        GUI.skin.label.fontSize = GUI.skin.button.fontSize = GUI.skin.box.fontSize = GUI.skin.textField.fontSize = 24;
        if (screen == Screen_.Play) { Hud(w); return; }
        GUILayout.BeginArea(new Rect(30, 30, 430, 660), GUI.skin.box);
        GUILayout.Label("STUDY LIFE 3D");
        if (screen == Screen_.Menu) {
            if (B("Oyuna Başla")) screen = Screen_.Play;
            if (B("Karakterim")) screen = Screen_.Character;
            if (B("Ders İstatistiklerim")) screen = Screen_.Stats;
            if (B("Görevler")) screen = Screen_.Tasks;
            if (B("Ayarlar")) screen = Screen_.Settings;
        } else {
            if (screen == Screen_.Character) {
                P.name = GUILayout.TextField(P.name, 16, GUILayout.Height(45));
                bool changed = true;
                if (B(P.longHair ? "Görünüm: Kadın" : "Görünüm: Erkek")) P.longHair = !P.longHair;
                else if (B("Ten rengi")) P.skin = (P.skin + 1) % Skins.Length;
                else if (B("Kıyafet rengi")) P.shirt = (P.shirt + 1) % Colors.Length;
                else if (B("Saç rengi")) P.hair = (P.hair + 1) % Colors.Length;
                else changed = false;
                if (changed) { Dress(); if (seat != null) model.localPosition = Vector3.down * .15f; }
            } else if (screen == Screen_.Stats) {
                GUILayout.Label($"{P.name}\nSeviye: {P.Level}\nXP: {P.xp}\nJeton: {P.coins}\nToplam çalışma: {P.minutes / 60} sa {P.minutes % 60} dk\nTamamlanan Pomodoro: {P.sessions}\nGünlük seri: {P.streak}");
            } else if (screen == Screen_.Tasks) {
                NewDay();
                GUILayout.Label($"Günlük görev:\n2 Pomodoro tamamla (+50 jeton)\nİlerleme: {Mathf.Min(P.todayCount, 2)}/2");
            } else {
                Stepper("Ders", ref P.work, 90); Stepper("Kısa mola", ref P.shortBreak, 30); Stepper("Uzun mola", ref P.longBreak, 60);
                if (B(P.sound ? "Ses: Açık" : "Ses: Kapalı")) P.sound = !P.sound;
                if (B("Grafik: " + (QualitySettings.shadows == ShadowQuality.Disable ? "Düşük" : "Yüksek")))
                    QualitySettings.shadows = QualitySettings.shadows == ShadowQuality.Disable ? ShadowQuality.All : ShadowQuality.Disable;
            }
            if (B("Geri")) { Save.Write(); screen = Screen_.Menu; }
        }
        GUILayout.EndArea();
    }

    void Hud(float w) {
        GUI.Box(new Rect(20, 20, 420, 45), $"Seviye {P.Level}  •  {P.xp} XP  •  {P.coins} jeton");
        if (GUI.Button(new Rect(w - 170, 20, 150, 55), "Menü")) screen = Screen_.Menu;
        if (message != "" && GUI.Button(new Rect(w / 2 - 240, 90, 480, 110), message + "\n(Kapat)")) message = "";
        if (seat == null) {
            var near = World.Seats.Find(s => Vector3.Distance(s.pos, body.transform.position) < 1.8f);
            if (near != null && GUI.Button(new Rect(w - 300, 590, 270, 90), "Otur ve Çalış")) Sit(near);
            return;
        }
        GUILayout.BeginArea(new Rect(w - 370, 370, 350, 330), GUI.skin.box);
        GUILayout.Label(seat.cafe);
        if (Running) {
            var left = TimeSpan.FromTicks(Math.Max(0, P.endTicks - DateTime.UtcNow.Ticks));
            GUILayout.Label($"{(P.onBreak ? "Mola" : "Ders")}: {(int)left.TotalMinutes:00}:{left.Seconds:00}");
            if (B(confirmStop ? "Emin misin? İptal et" : "Sayacı İptal Et")) {
                if (confirmStop) { P.endTicks = 0; Save.Write(); }
                confirmStop = !confirmStop;
            }
            if (confirmStop && B("Devam et")) confirmStop = false;
        } else {
            confirmStop = false;
            if (B("Derse Başla")) Begin(false);
            if (B("Molaya Başla")) Begin(true);
            if (B("Kalk")) Stand();
        }
        GUILayout.EndArea();
    }
}
