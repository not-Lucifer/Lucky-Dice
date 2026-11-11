using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private Player player;

    private void Update()
    {
        //turn the sprite so its local up (green arrow) points where the player is aiming
        transform.up = player.GetAimDirectionNormalized();
    }
}
