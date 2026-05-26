 using UnityEngine;

public class MenuAnimalAnimation : MonoBehaviour
{
    public AnimalAnimation[] animalAnimations;

    void Start()
    {
        for (int i = 0; i < animalAnimations.Length; i++)
        {
            int index = i;

            // Objeyi hedef pozisyona götür
            LeanTween.moveLocal(
                animalAnimations[index].sprites,
                animalAnimations[index].movePosition,
                1f
            );
        }
    }

    void StartScaleAnimation(GameObject obj)
    {
        LeanTween.scale(obj, Vector3.one * 0.9f, 0.5f)
            .setEaseInOutSine()
            .setLoopPingPong();
    }
}

[System.Serializable]
public class AnimalAnimation
{
    
    public GameObject sprites;
    public Vector2 movePosition;
}