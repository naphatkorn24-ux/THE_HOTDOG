using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    
    public Image Star_Image;
    public GameObject CustomerPefab;
    public GameObject BreadPrefab;
    public GameObject HotDogPrefab;
    public GameObject BaconPrefab;
    public GameObject SaladPrefab;
    public GameObject MustardPrefab;
    public GameObject KetchupPrefab;
    private GameObject Customer;
    private string Order;
    public TMP_Text OrderText;
    public GameObject YouWinPanel;
    public GameObject YouWinL2Panel;
    public GameObject YouLosePanel;
    public int TargetStar = 10;

    private float Star = 3;
    void Start()
    {
        ShowCustomer();
    }
    void Update()
    {
        Star_Image.rectTransform.sizeDelta = new Vector2(Star * 50, 50);
    }
    public void Send()
    {
        Debug.Log("send");
        float point = 0;
        string[] orders = Order.Split(' ');
        string newTxt = String.Join("#", orders);
        Debug.Log(newTxt);

        var Bread = GameObject.FindWithTag("BreadOnCutingBoard");
        var Bacon = GameObject.FindWithTag("BacOnCutingBoard");
        var HotDog = GameObject.FindWithTag("HotDogOnCutingBoard");
        var Salad = GameObject.FindWithTag("SaladOnCutingBoard");
        var Mustard = GameObject.FindWithTag("Yellow");
        var Ketchup = GameObject.FindWithTag("Red");
        string ans = "";

        int time = orders.Length;
        int score = 0;
        int list = 0;
        for (int i = 0; i < time; i++)
        {
            if (orders[i] == "Bread" && Bread != null)
            {
                score = score + 1;
            }
            if (orders[i] == "Salad" && Salad != null)
            {
                score = score + 1;
            }
            if (orders[i] == "Bacon" && Bacon != null)
            {
                score = score + 1;
            }
            if (orders[i] == "HotDog" && HotDog != null)
            {
                score = score + 1;
            }
            if (orders[i] == "Mustard" && Mustard != null)
            {
                score = score + 1;
            }
            if (orders[i] == "Ketchup" && Ketchup != null)
            {
                score = score + 1;
            }
        }
            if (Bread != null)
            {
                list = list + 1;
            }
            if (Salad != null)
            {
                list = list + 1;
            }
            if (Bacon != null)
            {
                list = list + 1;
            }
            if (HotDog != null)
            {
                list = list + 1;
            }
            if (Mustard != null)
            {
                list = list + 1;
            }
            if (Ketchup != null)
            {
                list = list + 1;
            
        }
        Scene scene = SceneManager.GetActiveScene();
        if (score == time && list == time)
        {
            if (scene.name == "GameScenesL1")
            {
                point = point + 0.5F;
            }
            if (scene.name == "GameScenesL2")
            {
                point = point + 0.25F;
            }
        }
        else
        {
            if (scene.name == "GameScenesL1")
            {
                point = point - 1;
            }
            if (scene.name == "GameScenesL2")
            {
                point = point - 2;
            }
        }
        Debug.Log($"point = {point}");
        AddStar( point );
        if (Bread != null)
        {
            Destroy(Bread);
            Instantiate(BreadPrefab);
        }
        if (HotDog != null)
        {
            Destroy(HotDog);
            Instantiate(HotDogPrefab);
        }
        if (Bacon != null)
        {
            Destroy(Bacon);
            Instantiate(BaconPrefab); 
        }
        if (Salad != null)
        {
            Destroy(Salad);
            Instantiate(SaladPrefab);
        }
        if (Mustard != null)
        {
            Destroy(Mustard);
            Instantiate(MustardPrefab);
        }
        if (Ketchup != null)
        {
            Destroy(Ketchup);
            Instantiate(KetchupPrefab);
        }
        if (scene.name == "GameScenesL1")
        {
            if (Star >= TargetStar)
            {
                YouWin();
            }
            else if (Star <= 0)
            {
                YouLose();
            }
            else
            {
                ShowCustomer();
            }
        }
        else if (scene.name == "GameScenesL2")
        {
            if (Star >= TargetStar)
            {
                YouWinL2();
            }
            else if (Star <= 0)
            {
                YouLose();
            }
            else
            {
                ShowCustomer();
            }
        }        
    }
    public void AddStar(float v)
    {   
        Star += v;
    }
    
    public void ShowCustomer()
    {
        if (Customer != null)
        {
            Destroy (Customer);
        }
        Customer  = Instantiate(CustomerPefab);
        //"Bread HotDog Bacon Salad Mustard Ketchup"
        string[] Meat = {" HotDog", " Bacon"," HotDog Bacon","" };
        Order = "Bread";
        Order = Order + Meat[UnityEngine.Random.Range(0, Meat.Length)];
        string[] Vegetable = { " Salad","" };
        Order = Order + Vegetable[UnityEngine.Random.Range(0, Vegetable.Length)];
        string[] Sauce = { " Mustard", ""," Ketchup" };
        Order = Order + Sauce[UnityEngine.Random.Range(0, Sauce.Length)];
        OrderText.text = Order;
    }
    public void Exit()
    {
        SceneManager.LoadScene("Title");
    }
    public void GoL2()
    {
        SceneManager.LoadScene("GameScenesL2");
    }
    public void YouWin()
    {
        YouWinPanel.SetActive(true);
    }
    public void YouWinL2()
    {
        YouWinL2Panel.SetActive(true);
    }
    public void YouLose()
    {
        YouLosePanel.SetActive(true);
    }
}
