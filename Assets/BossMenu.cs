using UnityEngine;
using UnityEngine.SceneManagement;

public class BossMenu : GenericThing
{
    public string swordSceneName;
    public string rusherSceneName = "RusherArena";

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void FightSwordBoss()
    {
        SceneManager.LoadScene(swordSceneName);
    }

    public void FightRusherBoss()
    {
        SceneManager.LoadScene(rusherSceneName);
    }
}
