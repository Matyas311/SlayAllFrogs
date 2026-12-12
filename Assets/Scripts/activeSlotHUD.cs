using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class activeSlotHUD : MonoBehaviour
{
    [SerializeField] playerLoadout loadout;
    [SerializeField] loadoutPanel panel;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text label;

    void OnEnable()
    {
        loadout.OnActiveChanged += HandleActiveChanged;
        loadout.OnLoadoutChanged += Refresh;
    }

    void OnDisable()
    {
        loadout.OnActiveChanged -= HandleActiveChanged;
        loadout.OnLoadoutChanged -= Refresh;
    }

    void HandleActiveChanged(int index) => Refresh();

    void Refresh()
    {
        ComboSlot slot = loadout.Slots[loadout.ActiveIndex];

        Sprite sprite = panel.GetSlotIcon(slot);
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        label.text = (loadout.ActiveIndex + 1) + ": " + ComboLookup.Describe(slot);
    }
}
