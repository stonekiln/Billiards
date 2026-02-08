using UnityEngine.SceneManagement;

public class StartButton : ButtonBase
{
    protected override void Push()
    {
        SceneManager.LoadScene(1);
    }
}