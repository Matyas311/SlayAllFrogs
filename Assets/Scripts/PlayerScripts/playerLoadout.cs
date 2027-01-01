using System;
using System.ComponentModel;
using UnityEngine;

public class playerLoadout : MonoBehaviour
{
    public event Action<int> OnActiveChanged;
    public event Action OnLoadoutChanged;

    [SerializeField] int startingEachElement = 2;
    [SerializeField] PlayerStats stats;
    [SerializeField] ComboSlot[] slots = new ComboSlot[3];


    private int activeIndex = 0;
    private float appliedGroundBonusHP;
    private float appliedWindBonusMS;
    private int[] owned = new int[Enum.GetValues(typeof(Element)).Length];

    public int ActiveIndex => activeIndex;
    public ComboSlot[] Slots => slots;
    public Element ActiveElement => slots[activeIndex].First;
    public ComboSlot ActiveSlot => slots[activeIndex];
    public int CountOf(Element e) => owned[(int)e];

    public bool IsPassiveCombo(Combo c) => c == Combo.Mirage || c == Combo.Dust;
    public bool IsSlotSelectable(int index) => !IsPassiveCombo(slots[index].ActiveCombo);
    public bool HasCombo(Combo target)
    {
        foreach (ComboSlot slot in slots)
            if (slot.ActiveCombo == target)
                return true;
        return false;
    }


    void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new ComboSlot();
            }
        }
    }

    void Start()
    {
        foreach (Element e in Enum.GetValues(typeof(Element)))
            if (e != Element.None) owned[(int)e] += startingEachElement;
        RefreshPassives();
        OnActiveChanged?.Invoke(activeIndex);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0.01f || Input.GetKeyDown(KeyCode.E)) Cycle(1);
        else if (scroll < -0.01f || Input.GetKeyDown(KeyCode.Q)) Cycle(-1);

    }

    void Cycle(int direction)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            activeIndex = (activeIndex + direction + slots.Length) % slots.Length;
            if (IsSlotSelectable(activeIndex))
                break;
        }
        OnActiveChanged?.Invoke(activeIndex);
    }

    public void RefreshPassives()
    {
        float hp = 0f, speed = 0f;

        foreach (ComboSlot slot in slots)
        {
            if (slot.IsEmpowered)
            {
                switch (slot.a)
                {
                    case Element.Ground: hp += 75f; break;
                    case Element.Wind: speed += 20f; break;
                }
            }
            else
            {
                AddPassive(slot.a, ref hp, ref speed);
                AddPassive(slot.b, ref hp, ref speed);
            }
        }

        stats.maxHP += hp - appliedGroundBonusHP;
        stats.moveSpeed += speed - appliedWindBonusMS;
        appliedGroundBonusHP = hp;
        appliedWindBonusMS = speed;

        stats.NotifyChanged();
    }

    static void AddPassive(Element e, ref float hp, ref float speed)
    {
        switch (e)
        {
            case Element.Ground: hp += 50f; break;
            case Element.Wind: speed += 10f; break;
        }
    }

    public void AddElement(Element e)
    {
        if (e == Element.None) return;
        owned[(int)e]++;
        OnLoadoutChanged?.Invoke();
    }

    public bool TryPlace(int slotIndex, int position, Element e)
    {
        if (e == Element.None || owned[(int)e] <= 0) return false;

        ComboSlot slot = slots[slotIndex];
        Element old = position == 0 ? slot.a : slot.b;
        if (old != Element.None) owned[(int)old]++;

        owned[(int)e]--;
        if (position == 0)
        {
            slot.a = e;
        }
        else
        {
            slot.b = e;
        }

        Changed();
        return true;
    }

    public void ClearSlot(int slotIndex)
    {
        ComboSlot slot = slots[slotIndex];
        if (slot.a != Element.None) owned[(int)slot.a]++;
        if (slot.b != Element.None) owned[(int)slot.b]++;
        slot.a = Element.None;
        slot.b = Element.None;
        Changed();
    }

    void Changed()
    {
        RefreshPassives();
        if (!IsSlotSelectable(activeIndex))
            Cycle(1);
        OnLoadoutChanged?.Invoke();
    }
}
