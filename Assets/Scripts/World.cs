using System.Collections.Generic;
using UnityEngine;

public class Seat { public Vector3 pos; public string cafe; }
public static class World {
    public static readonly List<Seat> Seats = new List<Seat>();
    static Material baseMat;

    public static GameObject Shape(PrimitiveType t, Vector3 pos, Vector3 size, Color c, Transform parent = null, bool solid = true) {
        if (!baseMat) baseMat = Resources.Load<Material>("Base") ?? new Material(Shader.Find("Standard"));
        var g = GameObject.CreatePrimitive(t);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos; g.transform.localScale = size;
        g.GetComponent<Renderer>().material = new Material(baseMat) { color = c };
        if (!solid) Object.Destroy(g.GetComponent<Collider>());
        return g;
    }
    static void Box(Vector3 p, Vector3 s, Color c, bool solid = true) => Shape(PrimitiveType.Cube, p, s, c, null, solid);
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    static void Sign(string text, Vector3 pos) {
        var t = new GameObject(text).AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = font; t.GetComponent<MeshRenderer>().material = font.material;
        t.text = text; t.fontSize = 64; t.characterSize = .12f; t.anchor = TextAnchor.MiddleCenter;
        t.transform.position = pos;
    }

    public static void Build() {
        Box(new Vector3(0, -.5f, 0), new Vector3(90, 1, 50), Hex("#8fae72"));
        Box(new Vector3(0, .01f, -4), new Vector3(90, .02f, 6), Hex("#4b4f57"), false);
        Sign("BALATÇIK • Üniversite Sokağı", new Vector3(0, 6, 14));
        string[] names = { "Study Cafe", "Coffe Cafe", "Moka Kafe", "Contra Coffe", "Nope Caffe Company" };
        string[] walls = { "#e8e0d0", "#b9825a", "#f4f4f2", "#45484d", "#2f4a46" };
        string[] floors = { "#c9b18f", "#7a5236", "#d8d8d8", "#6b6762", "#b59a6a" };
        for (int i = 0; i < 5; i++) {
            float x = (i - 2) * 15; var w = Hex(walls[i]); var wood = Hex("#8a5a36");
            Box(new Vector3(x, .02f, 8), new Vector3(12, .04f, 10), Hex(floors[i]), false);
            Box(new Vector3(x, 2, 13), new Vector3(12, 4, .3f), w);
            foreach (int side in new[] { -1, 1 }) {
                Box(new Vector3(x + side * 6, 2, 8), new Vector3(.3f, 4, 10), w);
                Box(new Vector3(x + side * 4, .6f, 3), new Vector3(4, 1.2f, .3f), w);
                var table = new Vector3(x + side * 3, 0, 8);
                float wide = i == 0 ? 2 : i == 1 ? 1.2f : i == 4 ? 3.5f : 2.4f;
                Box(table + Vector3.up * .8f, new Vector3(wide, .12f, 1.2f), wood);
                Box(table + Vector3.up * .4f, new Vector3(.2f, .8f, .2f), wood);
                Box(table + new Vector3(0, .98f, .1f), new Vector3(.5f, .3f, .05f), Color.black, false);
                Box(table + new Vector3(0, .25f, -1), new Vector3(.6f, .5f, .6f), w, false);
                Seats.Add(new Seat { pos = table + new Vector3(0, 0, -1), cafe = names[i] });
            }
            // bookshelf or counter with coffee machine
            Box(new Vector3(x, i == 0 ? 1.4f : .6f, 12.4f), new Vector3(4, i == 0 ? 2.8f : 1.2f, .8f), wood);
            if (i == 0) for (int b = 0; b < 12; b++) Box(new Vector3(x - 1.65f + b * .3f, 1.7f, 11.9f), new Vector3(.2f, .6f, .2f), Color.HSVToRGB(b / 12f, .6f, .8f), false);
            else Box(new Vector3(x + 1, 1.55f, 12.4f), new Vector3(.8f, .7f, .5f), Color.gray, false);
            Sign(names[i], new Vector3(x, 4.6f, 3));
            var lamp = new GameObject("lamp").AddComponent<Light>();
            lamp.transform.position = new Vector3(x, 3.5f, 8); lamp.color = Hex("#ffd9a0"); lamp.range = 9; lamp.intensity = .8f;
            Shape(PrimitiveType.Cylinder, new Vector3(x + 7.5f, 1, 0), new Vector3(.3f, 1, .3f), wood);
            Shape(PrimitiveType.Sphere, new Vector3(x + 7.5f, 2.6f, 0), Vector3.one * 2, Hex("#3f7d46"), null, false);
        }
    }
}
