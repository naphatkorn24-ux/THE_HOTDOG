using UnityEngine;
using UnityEngine.EventSystems;
namespace SaladNamespace
{
    public class Salad : MonoBehaviour
    {
        public GameObject SaladPrefab;

        private void OnMouseDown()
        {
            var Salad = GameObject.FindWithTag("SaladOnCutingBoard");
            Debug.Log(Salad);
            if (Salad == null)
            {
                Debug.Log($"{this}Salad");
                GameObject newObj = Instantiate(SaladPrefab);
                Destroy(gameObject);
            }

        }
    }
}