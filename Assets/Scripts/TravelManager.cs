using UnityEngine;
public class TravelManager : MonoBehaviour
{
    public Transform player;
    public string currentLocation = "Dar-e-Arqam School, Chichawatni";
    Vector3[] spots = {
        new Vector3(-48,1,-12), // village
        new Vector3(0,1,24),    // school
        new Vector3(52,1,18),   // college
        new Vector3(0,1,-58)    // university
    };
    string[] names = {
        "Chak No. 118/7-DR — Village Life",
        "Dar-e-Arqam School — Chichawatni",
        "Superior College — Mian Channu",
        "University of Kamalia"
    };
    public void Travel(int index)
    {
        if(index<0 || index>=spots.Length || player==null) return;
        player.position=spots[index]+new Vector3(0,0,-4);
        currentLocation=names[index];
        MissionManager.SetMessage("Arrived at: "+currentLocation);
    }
}
