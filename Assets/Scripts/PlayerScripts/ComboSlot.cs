using System;
using UnityEngine;

[Serializable]
public class ComboSlot
{
    public Element a = Element.None;
    public Element b = Element.None;
    public Combo ActiveCombo => (a != Element.None && b != Element.None && a != b) ? ComboLookup.Get(a, b) : Combo.None;
    public bool IsEmpowered => a != Element.None && a == b;
    public Element First => a != Element.None ? a : b;
}
