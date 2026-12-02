using System;
using UnityEngine;

[Serializable]
public class ComboSlot
{
    public Element a = Element.None;
    public Element b = Element.None;

    //temporary, until combos are added
    public Element First => a != Element.None ? a : b;
}
