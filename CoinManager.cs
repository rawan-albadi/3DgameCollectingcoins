using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class CoinManager : MonoBehaviour
{
    public int coincount;
    public TextMeshProUGUI textMeshPro;

    void Start()
    {

    }

    void Update()
    {

        textMeshPro.text = coincount.ToString();

    }
}
