using TMPro;
using UnityEngine;

public class ShowLocation : MonoBehaviour
{
    public TextMeshProUGUI placeTxt;
    public string location;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            placeTxt.enabled = true;
            placeTxt.text = location;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            placeTxt.enabled = false;
        }
    }
}
