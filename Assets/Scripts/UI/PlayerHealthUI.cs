using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Image armorBarImage;

    private void Start()
    {
        Player.Instance.OnHealthChanged += Player_OnHealthChanged;

        healthBarImage.fillAmount = 1f;
        armorBarImage.fillAmount = 1f;
    }

    private void Player_OnHealthChanged(object sender, Player.OnHealthChangedEventArgs e)
    {
        healthBarImage.fillAmount = e.healthNormalized;
        armorBarImage.fillAmount = e.armorNormalized;
    }
}
