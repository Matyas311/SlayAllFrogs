using System.Collections.Generic;
using UnityEditor.Analytics;
using UnityEditor.PackageManager;

public enum Combo { None, Plasma, Light, Magnet, Storm, Explosion, Ice, Dust, Lava, Mud, Mirage }

public static class ComboLookup
{
    static readonly Dictionary<(Element, Element), Combo> map = Build();

    static Dictionary<(Element, Element), Combo> Build()
    {
        var d = new Dictionary<(Element, Element), Combo>();
        void Add(Element x, Element y, Combo c) { d[(x, y)] = c; d[(y, x)] = c; }

        Add(Element.Fire, Element.Electricity, Combo.Plasma);
        Add(Element.Water, Element.Electricity, Combo.Light);
        Add(Element.Ground, Element.Electricity, Combo.Magnet);
        Add(Element.Wind, Element.Electricity, Combo.Storm);
        Add(Element.Fire, Element.Wind, Combo.Explosion);
        Add(Element.Water, Element.Wind, Combo.Ice);
        Add(Element.Ground, Element.Wind, Combo.Dust);
        Add(Element.Fire, Element.Ground, Combo.Lava);
        Add(Element.Water, Element.Ground, Combo.Mud);
        Add(Element.Fire, Element.Water, Combo.Mirage);
        return d;
    }

    public static Combo Get(Element a, Element b) => map.TryGetValue((a, b), out Combo c) ? c : Combo.None;

    public static string Describe(ComboSlot slot)
    {
        if (slot.a == Element.None && slot.b == Element.None) return "Plain bullet";
        if (slot.a == Element.None || slot.b == Element.None) return slot.First.ToString();
        if (slot.a == slot.b) return "Empowered " + slot.a;
        return Get(slot.a, slot.b).ToString();
    }
}
