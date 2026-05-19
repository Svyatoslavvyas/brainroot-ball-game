using UnityEngine;

public class WinWall : MonoBehaviour
{
    public GameObject winPanel;
    public UnityEngine.UI.Text winText;
    public UnityEngine.UI.Text coinText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 0f;

            winPanel.SetActive(true);

            winText.text = "YOU WIN! 🎉";
            coinText.text = "Coins collected: " + GameManager.instance.coins;
        }
    }
}