using UnityEngine;

[System.Serializable]
public struct ElementBulletSet
{
    public GameObject fire;
    public GameObject water;
    public GameObject ground;
    public GameObject wind;
    public GameObject electricity;

    public GameObject Get(Element e)
    {
        switch (e)
        {
            case Element.Fire: return fire;
            case Element.Water: return water;
            case Element.Ground: return ground;
            case Element.Wind: return wind;
            case Element.Electricity: return electricity;
            default: return null;
        }
    }
}

[System.Serializable]
public struct ComboBulletSet
{
    public GameObject storm;
    public GameObject ice;
    public GameObject explosion;
    public GameObject magnet;
    public GameObject light;
    public GameObject lava;
    public GameObject mud;

    public GameObject Get(Combo c)
    {
        switch (c)
        {
            case Combo.Storm: return storm;
            case Combo.Ice: return ice;
            case Combo.Explosion: return explosion;
            case Combo.Magnet: return magnet;
            case Combo.Light: return light;
            case Combo.Lava: return lava;
            case Combo.Mud: return mud;
            default: return null;
        }
    }
}

[System.Serializable]
public struct ElementBullet
{
    public Element element;
    public GameObject prefab;
}
