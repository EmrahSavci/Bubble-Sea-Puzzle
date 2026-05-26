using UnityEngine;

public class WinPanel : MonoBehaviour
{
    public WinPanelAnimalAnimation[] animalAnimations;
    void Start()
    {
        for (int i = 0; i < animalAnimations.Length; i++)
        {
            LeanTween.moveLocal(animalAnimations[i].animal, animalAnimations[i].movePos,1f).setLoopPingPong();
        }
    }

   
}
[System.Serializable]
public class WinPanelAnimalAnimation
{
    public GameObject animal;
    public Vector2 movePos;
}

