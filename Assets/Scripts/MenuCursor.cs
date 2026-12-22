using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class MenuCursor : MonoBehaviour
{
    [Header("Items & Cursor")]
    [SerializeField] private Button[] items;
    [SerializeField] private RectTransform cursorRect;
    [SerializeField] private float cursorOffsetX = -28f;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(0.106f, 0.231f, 0.471f, 1f);
    [SerializeField] private Color selectedColor = new Color(1f, 0.851f, 0.259f, 1f);
    [SerializeField] private Color normalTextColor = new Color(0.957f, 0.969f, 1f, 1f);
    [SerializeField] private Color selectedTextColor = new Color(0.075f, 0.149f, 0.310f, 1f);

    private int selectedIndex;
    private int enabledFrame;

    private void Awake()
    {
        if (items == null)
        {
            return;
        }

        for (int i = 0; i < items.Length; i++)
        {
            Button btn = items[i];
            if (btn == null)
            {
                continue;
            }

            // Disable EventSystem navigation so Enter is handled strictly once by MenuCursor.
            Navigation nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;

            int capturedIndex = i;
            EventTrigger trigger = btn.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = btn.gameObject.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry enterEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerEnter
            };
            enterEntry.callback.AddListener(_ => SetSelectedIndex(capturedIndex));
            trigger.triggers.Add(enterEntry);
        }
    }

    private void OnEnable()
    {
        selectedIndex = 0;
        enabledFrame = Time.frameCount;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        ApplyVisuals();
    }

    private void Update()
    {
        if (items == null || items.Length == 0)
        {
            return;
        }

        // Prevent a single Enter press that opened this panel from immediately clicking an item inside it.
        if (Time.frameCount == enabledFrame)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)
        {
            SetSelectedIndex((selectedIndex + 1) % items.Length);
        }
        else if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
        {
            SetSelectedIndex((selectedIndex - 1 + items.Length) % items.Length);
        }

        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            Button current = items[selectedIndex];
            if (current != null && current.interactable)
            {
                current.onClick.Invoke();
            }
        }
    }

    public Button[] Items => items;

    public void AddItem(Button btn)
    {
        if (btn == null)
        {
            return;
        }

        int newIndex = items != null ? items.Length : 0;
        Button[] updated = new Button[newIndex + 1];
        if (items != null)
        {
            System.Array.Copy(items, updated, items.Length);
        }
        updated[newIndex] = btn;
        items = updated;

        Navigation nav = btn.navigation;
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;

        EventTrigger trigger = btn.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = btn.gameObject.AddComponent<EventTrigger>();
        }
        trigger.triggers.Clear();

        int capturedIndex = newIndex;
        EventTrigger.Entry enterEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        enterEntry.callback.AddListener(_ => SetSelectedIndex(capturedIndex));
        trigger.triggers.Add(enterEntry);

        ApplyVisuals();
    }

    public void SetSelectedIndex(int index)
    {
        if (items == null || items.Length == 0)
        {
            return;
        }

        selectedIndex = Mathf.Clamp(index, 0, items.Length - 1);
        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        if (items == null || items.Length == 0)
        {
            return;
        }

        for (int i = 0; i < items.Length; i++)
        {
            Button btn = items[i];
            if (btn == null)
            {
                continue;
            }

            bool isSelected = i == selectedIndex;
            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.color = isSelected ? selectedColor : normalColor;
            }

            TMP_Text label = btn.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.color = isSelected ? selectedTextColor : normalTextColor;
            }
        }

        if (cursorRect != null && items[selectedIndex] != null)
        {
            RectTransform itemRect = items[selectedIndex].GetComponent<RectTransform>();
            if (itemRect != null)
            {
                float leftEdgeX = itemRect.anchoredPosition.x - itemRect.sizeDelta.x * itemRect.pivot.x;
                cursorRect.anchoredPosition = new Vector2(leftEdgeX + cursorOffsetX, itemRect.anchoredPosition.y);
            }
        }
    }
}
