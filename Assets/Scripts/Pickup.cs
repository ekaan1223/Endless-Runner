using UnityEngine;

public abstract class PickUp : MonoBehaviour
{
    const string playerString = "Player";
    [SerializeField] float rotationSpeed = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(playerString))
        {
            OnPick();
            Destroy(gameObject);

        }
    }
    protected abstract void OnPick();
}
