using System;
using UnityEngine;

public class playerLoadout : MonoBehaviour
{
    public event Action<int> OnActiveChanged;

    [SerializeField] PlayerStats stats;
    [SerializeField] ComboSlot[] slots = new ComboSlot[3];

    private int activeIndex = 0;
    private float appliedGroundBonusHP;
    private float appliedWindBonusMS;

    public int ActiveIndex => activeIndex;
    public ComboSlot[] Slots => slots;
    public Element ActiveElement => slots[activeIndex].First;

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
        activeIndex = (activeIndex + direction + slots.Length) % slots.Length;
        Debug.Log("Active slot " + activeIndex + ": " + ActiveElement);
        OnActiveChanged?.Invoke(activeIndex);
    }

    public void RefreshPassives()
    {
        float hp = 0f, speed = 0f;

        foreach (ComboSlot slot in slots)
        {
            AddPassive(slot.a, ref hp, ref speed);
            AddPassive(slot.b, ref hp, ref speed);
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
}
