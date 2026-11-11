using UnityEngine.SceneManagement;

public static class Loader
{
    //the names must match the scene file names exactly, because Load uses the enum name as the scene name
    public enum Scene
    {
        GameScene,
    }

    public static void Load(Scene targetScene)
    {
        SceneManager.LoadScene(targetScene.ToString());
    }
}
