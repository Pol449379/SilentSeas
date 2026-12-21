using TMPro;
using System.Collections;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public void OnShipDestroyed(GameObject ship)
    {
        if (ship.GetComponent<EnemyController>())
        {
            ShowMessage("Victory");
        }
        if (ship.GetComponent<PlayerController>())
        {
            ShowMessage("Defeat");
        }
    }

    void ShowMessage(string message)
    {
        TMP_Text TextObject = FindAnyObjectByType<TMP_Text>();
        TextObject.text = message;
        TextObject.enabled = true;
        StartCoroutine(QuitAfterDelay(3f));
    }

    IEnumerator QuitAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
