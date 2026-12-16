using System;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ElementButton
{
    public Element element;
    public Button button;
    public TMP_Text countText;
}

[Serializable]
public class ComboUI
{
    public Button slotA, slotB, clear;
    public Image imgA, imgB, imgResult;
    public TMP_Text resultText;
}

public class loadoutPanel : MonoBehaviour
{
    [SerializeField] playerLoadout loadout;
    [SerializeField] GameObject root;
    [SerializeField] ElementButton[] elementButtons;
    [SerializeField] ComboUI[] combos;
    [SerializeField] Sprite[] elementSprites;
    [SerializeField] Sprite[] comboSprites;
    [SerializeField] Sprite plainBulletSprite;
    [SerializeField] Image heldIcon;
    [SerializeField] Vector2 holdOffset = new Vector2(24f, -24f);

    private Element selected = Element.None;
    private bool isOpen;

    void OnEnable() => loadout.OnLoadoutChanged += Refresh;
    void OnDisable() => loadout.OnLoadoutChanged -= Refresh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        root.SetActive(false);
        foreach (ElementButton eb in elementButtons)
        {
            Element e = eb.element;
            eb.button.onClick.AddListener(() => SetSelected(selected == e ? Element.None : e));
        }

        for (int i = 0; i < combos.Length; i++)
        {
            int slot = i;
            combos[i].slotA.onClick.AddListener(() => PlaceSelected(slot, 0));
            combos[i].slotB.onClick.AddListener(() => PlaceSelected(slot, 1));
            if (combos[i].clear != null)
                combos[i].clear.onClick.AddListener(() => loadout.ClearSlot(slot));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) Toggle();

        if (!isOpen || selected == Element.None) return;

        heldIcon.rectTransform.position = (Vector2)Input.mousePosition + holdOffset;

        if (Input.GetMouseButtonDown(1))
            SetSelected(Element.None);
    }

    void Toggle()
    {
        if (!isOpen && Time.timeScale == 0f) return;

        isOpen = !isOpen;
        root.SetActive(isOpen);
        Time.timeScale = isOpen ? 0f : 1f;
        SetSelected(Element.None);
        if (isOpen) Refresh();
    }

    void PlaceSelected(int slot, int position)
    {
        if (selected == Element.None) return;

        if (loadout.TryPlace(slot, position, selected))
            SetSelected(Element.None);
    }

    void Refresh()
    {
        foreach (ElementButton eb in elementButtons)
        {
            int count = loadout.CountOf(eb.element);
            eb.countText.text = "x" + count;
            eb.button.interactable = count > 0;
        }

        for (int i = 0; i < combos.Length; i++)
        {
            ComboSlot slot = loadout.Slots[i];
            combos[i].imgA.sprite = GetSprite(elementSprites, (int)slot.a);
            combos[i].imgB.sprite = GetSprite(elementSprites, (int)slot.b);
            combos[i].resultText.text = ComboLookup.Describe(slot);

            Sprite icon = GetSlotIcon(slot);

            combos[i].imgResult.sprite = icon;
            combos[i].imgResult.enabled = icon != null;
        }
    }

    static Sprite GetSprite(Sprite[] list, int index) => (list != null && index >= 0 && index < list.Length) ? list[index] : null;

    public Sprite GetSlotIcon(ComboSlot slot)
    {
        if (slot.a != Element.None && slot.b != Element.None && slot.a != slot.b)
        {
            Combo combo = ComboLookup.Get(slot.a, slot.b);
            return combo == Combo.None ? null : GetSprite(comboSprites, (int)combo);
        }
        if (slot.First != Element.None)
            return GetSprite(elementSprites, (int)slot.First);

        return plainBulletSprite;

    }

    void SetSelected(Element e)
    {
        selected = e;
        heldIcon.enabled = e != Element.None;
        if (e != Element.None)
            heldIcon.sprite = GetSprite(elementSprites, (int)e);
    }


}
