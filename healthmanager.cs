using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class healthmanager : MonoBehaviour
{
    public int healthcount;
    public TextMeshProUGUI health;

    void Start()
    {

    }

    void Update()
    {

       health.text ="Current Health: "+ healthcount.ToString();

    }
}
