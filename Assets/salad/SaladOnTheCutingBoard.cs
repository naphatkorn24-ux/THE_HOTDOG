using UnityEngine;
using UnityEngine.EventSystems;

public class SaladOnCutingBoard : MonoBehaviour
{
    public GameObject SaladPrefab;

    private void OnMouseDown()
    {
        var Salad = GameObject.FindWithTag("Salad");
        Debug.Log(Salad);
        if (Salad == null)
        {
            Debug.Log($"{this}SaladOnCutingBoard");
            GameObject newObj = Instantiate(SaladPrefab);
            Destroy(gameObject);
        }

    }
}
