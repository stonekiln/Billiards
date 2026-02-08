using UnityEngine;

public class ExitButton : ButtonBase
{
    protected override void Push()
    {
        Application.Quit();
    }
}