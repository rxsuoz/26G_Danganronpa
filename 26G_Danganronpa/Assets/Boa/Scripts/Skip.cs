using UnityEngine;

public class Skip : MonoBehaviour
{
    public void StorySkip()
    {
        StoryManager.instance.TextSpeed = 0.0000001f;
        StoryManager.instance.isSkip = true;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 1000;
    }
}
