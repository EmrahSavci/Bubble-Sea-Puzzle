using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalItemUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text countText;
    [SerializeField] private GameObject checkmark;


    public RectTransform IconRect => iconImage.rectTransform;//Patlatılan hedefin ikonunun RectTransform'ını döndürür, böylece patlama efektini bu konuma yerleştirebiliriz.
    public void SetIcon(Sprite sprite)
    {
        iconImage.enabled = true;
        iconImage.sprite = sprite;
    }

    public void SetCount(int count)
    {
        countText.enabled = true;
        countText.text = count.ToString();
    }

    public void SetCompleted(bool completed)
    {
        countText.gameObject.SetActive(!completed);
        checkmark.GetComponent<Image>().enabled = completed;
        checkmark.SetActive(completed);
    }
}