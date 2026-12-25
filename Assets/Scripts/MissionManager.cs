using UnityEngine;
public class MissionManager : MonoBehaviour
{
    public static string CurrentMessage = "Main Mission: Explore your school.";
    public static void SetMessage(string message) { CurrentMessage=message; }
    void Start()
    {
        SetMessage("Level 1: Go to the school assembly ground.");
    }
}
