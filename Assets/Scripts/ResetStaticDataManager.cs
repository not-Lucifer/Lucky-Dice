using UnityEngine;

public class ResetStaticDataManager : MonoBehaviour
{
    private void Awake()
    {
        //static events survive a scene reload and would still hold the listeners of the old scene
        Enemy.ResetStaticData();
    }
}
