using System.Collections;
using TMPro;
using UnityEngine;

public class HordeEventUI : MonoBehaviour
{
    public static HordeEventUI Instance;

    [SerializeField] private TMP_Text announcementText;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private float announcementDuration = 2f;

    private Coroutine announcementCoroutine;

    private void Awake()
    {
        Instance = this;
        HideAll();
    }

    public void ShowHordeIncoming()
    {
        if (announcementCoroutine != null)
            StopCoroutine(announcementCoroutine);

        announcementCoroutine = StartCoroutine(AnnouncementRoutine());
    }

    private IEnumerator AnnouncementRoutine()
    {
        announcementText.gameObject.SetActive(true);
        yield return new WaitForSeconds(announcementDuration);
        announcementText.gameObject.SetActive(false);
        announcementCoroutine = null;
    }

    public void ShowWave(int currentWave, int totalWaves)
    {
        waveText.text = $"WAVE {currentWave} / {totalWaves}";
        waveText.gameObject.SetActive(true);
    }

    public void HideAll()
    {
        if (announcementText != null)
            announcementText.gameObject.SetActive(false);

        if (waveText != null)
            waveText.gameObject.SetActive(false);
    }
}
