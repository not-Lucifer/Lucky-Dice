using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioClipRefSO audioClipRefSO;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float volume = 0.5f;
    [SerializeField] private float shootVolumeMultiplier = 0.35f; //shots are fired many times a second, so they are quieter
    [SerializeField] private float enemyKilledVolumeMultiplier = 0.4f; //kills also come in bursts

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one SoundManager instance");
        }
        Instance = this;
    }

    private void Start()
    {
        DiceManager.Instance.OnDiceRolled += DiceManager_OnDiceRolled;
        DiceManager.Instance.OnJackpotTriggered += DiceManager_OnJackpotTriggered;
        Player.Instance.OnAttackFired += Player_OnAttackFired;
        Player.Instance.OnDied += Player_OnDied;
        Enemy.OnAnyEnemyKilled += Enemy_OnAnyEnemyKilled;
        ShopManager.Instance.OnShopItemBought += ShopManager_OnShopItemBought;
    }

    private void DiceManager_OnDiceRolled(object sender, DiceManager.OnDiceRolledEventArgs e)
    {
        if (e.isLuckyNumber)
        {
            PlaySound(audioClipRefSO.luckyNumberRoll);
        }
        else
        {
            PlaySound(audioClipRefSO.diceRoll);
        }
    }

    private void DiceManager_OnJackpotTriggered(object sender, EventArgs e)
    {
        PlaySound(audioClipRefSO.jackpot);
    }

    private void Player_OnAttackFired(object sender, Player.OnAttackFiredEventArgs e)
    {
        PlaySound(audioClipRefSO.shoot, shootVolumeMultiplier);
    }

    private void Player_OnDied(object sender, EventArgs e)
    {
        PlaySound(audioClipRefSO.gameOver);
    }

    private void Enemy_OnAnyEnemyKilled(object sender, Enemy.OnAnyEnemyKilledEventArgs e)
    {
        PlaySound(audioClipRefSO.enemyKilled, enemyKilledVolumeMultiplier);
    }

    private void ShopManager_OnShopItemBought(object sender, EventArgs e)
    {
        PlaySound(audioClipRefSO.shopItemBought);
    }

    private void PlaySound(AudioClip[] audioClipArray, float volumeMultiplier = 1f)
    {
        //no clips assigned yet is fine, the game just stays silent for that sound
        if (audioClipArray == null || audioClipArray.Length == 0) return;

        AudioClip audioClip = audioClipArray[UnityEngine.Random.Range(0, audioClipArray.Length)];

        //PlayOneShot plays a clip on top of whatever the AudioSource is already playing, so sounds can overlap
        audioSource.PlayOneShot(audioClip, volume * volumeMultiplier);
    }
}
