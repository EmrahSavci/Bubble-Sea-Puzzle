using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterButtonUI : MonoBehaviour
{
    [field: SerializeField] public Button Button { get; private set; }

    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private GameObject selectedFrame;

    public void SetIcon(Sprite sprite)
    {
        iconImage.sprite = sprite;
    }

    public void SetCount(int count)
    {
        countText.text = count.ToString();
    }

    public void SetSelected(bool selected)
    {
        if (selectedFrame != null)
            selectedFrame.SetActive(selected);
    }
}