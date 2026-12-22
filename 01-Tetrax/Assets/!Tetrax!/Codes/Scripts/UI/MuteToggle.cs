using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class MuteToggle : MonoBehaviour
{
    [SerializeField] private bool isSfx;

    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnValueChanged);
    }

    private void OnEnable()
    {
        string key = isSfx ? "SfxMuted" : "MusicMuted";
        toggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(key, 0) == 0);
    }

    private void OnValueChanged(bool isOn)
    {
        if (AudioManager.Instance == null) return;

        if (isSfx) AudioManager.Instance.ToggleSfx(!isOn);
        else AudioManager.Instance.ToggleMusic(!isOn);
    }
}
