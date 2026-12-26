using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private SoundGroup group;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.maxValue = AudioManager.MaxVolume;
    }

    private void OnEnable()
    {
        slider.SetValueWithoutNotify(AudioManager.GetVolume(group));
    }

    // Called by the slider.
    public void ChangeVolume(float volume)
    {
        AudioManager.Instance.SetVolume(group, (int)volume);
        AudioManager.Instance.PlayFocusSfx();
    }
}
