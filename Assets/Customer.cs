using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public List<Sprite> Pictures;
    private SpriteRenderer sr;
    void Start()
    {
       sr = GetComponent<SpriteRenderer>();
       int i = Random.Range(0, Pictures.Count);
       sr.sprite = Pictures[i];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
