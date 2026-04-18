using UnityEngine;

public class Apple : PickUp
{
    [SerializeField] int value = -200;

    protected override void OnPick()
    {
        if (ScoreManager.instance != null)
        {
            Debug.Log("Picked apple!");
            ScoreManager.instance.AddScore(value);
        }
        else
        {
            Debug.LogError("ScoreManager is missing!");
        }
    }
}