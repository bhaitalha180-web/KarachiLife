using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public PlayerController player;
    public Motorcycle bike;
    public OrbitCamera cam;
    public Button enterButton, pauseButton, resumeButton, qualityButton;
    public GameObject pauseMenu, driveControls;
    public Text enterLabel, qualityLabel;
    bool low;

    void Start()
    {
        Application.targetFrameRate = 60;
        enterButton.onClick.AddListener(ToggleRide);
        pauseButton.onClick.AddListener(() => Pause(true));
        resumeButton.onClick.AddListener(() => Pause(false));
        qualityButton.onClick.AddListener(() => SetLow(!low));
        SetLow(PlayerPrefs.GetInt("low", 0) == 1);
        Pause(false);
        driveControls.SetActive(false);
    }

    void Update()
    {
        bool near = Vector3.Distance(player.transform.position, bike.transform.position) < 2.5f;
        enterButton.gameObject.SetActive(bike.Driven ? Mathf.Abs(bike.Speed) < 1f : near);
        enterLabel.text = bike.Driven ? "GET OFF" : "RIDE";
        if (Input.GetKeyDown(KeyCode.E) && enterButton.gameObject.activeSelf) ToggleRide();
        if (Input.GetKeyDown(KeyCode.Escape)) Pause(!pauseMenu.activeSelf);
    }

    void ToggleRide()
    {
        if (!bike.Driven) SetRiding(true);
        else
        {
            foreach (float side in new[] { -1.1f, 1.1f })
            {
                Vector3 p = bike.transform.position + bike.transform.right * side + Vector3.up * 0.1f;
                if (Physics.CheckCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.4f, 0.3f)) continue;
                player.transform.position = p;
                SetRiding(false);
                return;
            }
        }
    }

    void SetRiding(bool on)
    {
        bike.Stop();
        bike.Driven = on;
        bike.rider.SetActive(on);
        player.gameObject.SetActive(!on);
        driveControls.SetActive(on);
        cam.target = on ? bike.transform : player.transform;
        cam.followHeading = on;
    }

    void Pause(bool on) { pauseMenu.SetActive(on); Time.timeScale = on ? 0 : 1; }

    void SetLow(bool on)
    {
        low = on;
        QualitySettings.shadows = on ? ShadowQuality.Disable : ShadowQuality.All;
        QualitySettings.shadowDistance = 40f;
        QualitySettings.antiAliasing = on ? 0 : 2;
        qualityLabel.text = "GRAPHICS: " + (on ? "LOW" : "HIGH");
        PlayerPrefs.SetInt("low", on ? 1 : 0);
    }
}
