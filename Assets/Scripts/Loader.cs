using UnityEngine.SceneManagement;

public static class Loader
{
    //the names must match the scene file names exactly, because Load uses the enum name as the scene name
    public enum Scene
    {
        MainMenuScene,
        GameScene,
        LoadingScene,
    }

    private static Scene targetScene;

    public static void Load(Scene targetScene)
    {
        Loader.targetScene = targetScene;

        //show the small LoadingScene first, it then loads the real target (see LoaderCallback)
        SceneManager.LoadScene(Scene.LoadingScene.ToString());
    }

    public static void LoaderCallback()
    {
        SceneManager.LoadScene(targetScene.ToString());
    }
}
