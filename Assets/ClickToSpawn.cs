using UnityEngine;
using UnityEngine.EventSystems;

public class ClickToSpawn : MonoBehaviour
{
    public GameObject NewPrefab;

    private void OnMouseDown()
    {
        var Old = GameObject.FindWithTag(NewPrefab.tag);
        Debug.Log(Old);
        if (Old == null)
        {
            Debug.Log($"{this}New");
            GameObject newObj = Instantiate(NewPrefab);
            Destroy(gameObject);
        }
    }
}
