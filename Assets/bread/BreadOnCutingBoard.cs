using UnityEngine;
using UnityEngine.EventSystems;

public class BreadOnCutingBoard : MonoBehaviour
{
    public GameObject BreadPrefab;

    private void OnMouseDown()
    {
        var Bread = GameObject.FindWithTag("Bread");
        Debug.Log(Bread);
        if (Bread == null)
        {
            Debug.Log($"{this}BreadOnCutingBoard");
            GameObject newObj = Instantiate(BreadPrefab);
            Destroy(gameObject);
        }

    }
}
