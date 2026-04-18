using UnityEngine;

public class Coin : PickUp
{
    [SerializeField] int value = 100;

    protected override void OnPick()
    {
        if (ScoreManager.instance != null)
        {
            Debug.Log("Picked coin!");
            ScoreManager.instance.AddScore(value);
        }
        else
        {
            Debug.LogError("ScoreManager is missing!");
        }
    }
}