using UnityEngine;

public class MapController : MonoBehaviour
{
    public LevelSelectButtons[] levelSelectButtons;

    void Start()
    {
        int count = 1;
        for (int i = 0; i < levelSelectButtons.Length; i++)
        {
            for (int j = 0; j < levelSelectButtons[i].buttons.Count; j++)
            {
                levelSelectButtons[i].buttons[j].SetButtonInfo(count);
                count++;
            }
        }
    }
}
