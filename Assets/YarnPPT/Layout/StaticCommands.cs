using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class StaticCommands
{
    [YarnCommand("beginClickBullets")]
    public static void BeginClickBullets()
    {
        PPTRunner.Instance.MarkWaitOnLine(true);
    }

    [YarnCommand("endClickBullets")]
    public static void EndClickBullets()
    {
        PPTRunner.Instance.MarkWaitOnLine(false);
    }

    [YarnCommand("graphic")]
    public static void Graphic()
    {

    }

    [YarnCommand("waitClick")]
    public static void WaitClick()
    {
        PPTRunner.Instance.MarkWaitForInput();
    }
}
