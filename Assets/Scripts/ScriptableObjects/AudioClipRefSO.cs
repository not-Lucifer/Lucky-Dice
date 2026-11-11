using UnityEngine;

[CreateAssetMenu()]
public class AudioClipRefSO : ScriptableObject
{
    //arrays, so every sound can have a few variations and one is picked at random
    public AudioClip[] diceRoll;
    public AudioClip[] luckyNumberRoll;
    public AudioClip[] jackpot;
    public AudioClip[] shoot;
    public AudioClip[] enemyKilled;
    public AudioClip[] shopItemBought;
    public AudioClip[] gameOver;
}
