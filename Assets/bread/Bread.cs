using UnityEngine;
using UnityEngine.EventSystems;

public class Bread : MonoBehaviour
{
    public GameObject BreadPrefab;

    private void OnMouseDown()
    {
        var Bread = GameObject.FindWithTag("BreadOnCutingBoard");
        Debug.Log(Bread);
        if (Bread == null)
        {
            Debug.Log($"{this}Bread");
            GameObject newObj = Instantiate(BreadPrefab);
            Destroy(gameObject);
        }
        
    }
}
