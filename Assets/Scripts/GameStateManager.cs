using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public void StopTime()
    {
        Time.timeScale = 0f;
    }

    public void ResumeTime()
    {
        Time.timeScale = 1f;
    }
    
    public void ToggleMute(bool isMuted)
    {
        AudioListener.volume = isMuted ? 0f : 1f;
    }
    
}
