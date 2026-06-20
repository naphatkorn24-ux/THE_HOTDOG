using UnityEngine;
using UnityEngine.EventSystems;

public class Send : MonoBehaviour
{
    public GameObject Gm;

    private void OnMouseDown()
    {
        Gm.SendMessage("Send");
    }
}
