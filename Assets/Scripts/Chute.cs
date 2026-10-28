using System.Collections;
using UnityEngine;

public class Chute : MonoBehaviour
{
    [SerializeField] private Inventory receiveInventory;
    [SerializeField] private float transfer = 2f;

    public void SendItem(Inventory sender, string nameOfItem)
    {
        //does sender have the item, remove if yes, then begin to tranfer
        if (!sender.HasItem(nameOfItem))
        {
            Debug.Log("Does not have item");
            return;
        }
        sender.RemoveItem(nameOfItem);
        StartCoroutine(TransferRoutine(nameOfItem));
    }

    private IEnumerator TransferRoutine(string nameOfItem)
    {
        //chute travel then add item to the receiving player
        Debug.Log("Transfer" + nameOfItem);
        yield return new WaitForSeconds(transfer);
        receiveInventory.AddItem(nameOfItem);
        Debug.Log(nameOfItem + "delivered");
    }
}
