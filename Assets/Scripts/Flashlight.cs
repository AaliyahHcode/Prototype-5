using UnityEngine;

public class Flashlight : MonoBehaviour
{
    private Inventory inventory;
    [SerializeField] private GameObject flashlightObj;
    private void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (inventory.HasItem("Flashlight"))
        {
            flashlightObj.SetActive(true);
        }
        else
        {
            flashlightObj.SetActive(false);
        }
    }
}
