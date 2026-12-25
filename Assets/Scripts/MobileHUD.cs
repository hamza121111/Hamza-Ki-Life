using UnityEngine;
public class MobileHUD : MonoBehaviour
{
    PlayerController player;
    TravelManager travel;
    bool showTravel;
    void Start()
    {
        player=FindObjectOfType<PlayerController>();
        travel=FindObjectOfType<TravelManager>();
    }
    void OnGUI()
    {
        GUI.skin.button.fontSize= Mathf.Clamp(Screen.height/35,14,24);
        GUI.skin.label.fontSize= Mathf.Clamp(Screen.height/42,13,21);
        float w=Screen.width, h=Screen.height;
        GUI.Box(new Rect(12,12,Mathf.Min(460,w-24),118),
            "HAMZA KI LIFE  |  LEVEL "+SchoolLifeManager.Level+
            "\n"+MissionManager.CurrentMessage+
            "\n"+SchoolLifeManager.SchoolStatus+"  |  "+SchoolLifeManager.Lesson);
        if(GUI.Button(new Rect(w-155,15,140,48),"LOCATIONS")) showTravel=!showTravel;
        if(showTravel)
        {
            GUI.Box(new Rect(w-280,70,268,245),"TRAVEL");
            string[] labels={"Village 118/7-DR","School Chichawatni","College Mian Channu","University Kamalia"};
            for(int i=0;i<labels.Length;i++)
                if(GUI.Button(new Rect(w-268,105+i*48,244,42),labels[i])) { travel?.Travel(i); showTravel=false; }
        }
        if(player==null) return;
        float bx=18, by=h-180;
        GUI.Box(new Rect(bx,by,174,160),"MOVE");
        if(GUI.RepeatButton(new Rect(bx+58,by+12,58,42),"UP")) player.MobileMove=new Vector2(0,1);
        else if(GUI.RepeatButton(new Rect(bx+58,by+102,58,42),"DOWN")) player.MobileMove=new Vector2(0,-1);
        else if(GUI.RepeatButton(new Rect(bx+8,by+57,48,42),"LEFT")) player.MobileMove=new Vector2(-1,0);
        else if(GUI.RepeatButton(new Rect(bx+116,by+57,48,42),"RIGHT")) player.MobileMove=new Vector2(1,0);
        else player.MobileMove=Vector2.zero;
        if(GUI.RepeatButton(new Rect(w-145,h-155,125,55),"RUN")) player.RunHeld=true; else player.RunHeld=false;
        if(GUI.Button(new Rect(w-145,h-88,125,55),"JUMP")) player.JumpPressed=true;
        if(GUI.Button(new Rect(w-285,h-88,125,55),"INTERACT")) FindObjectOfType<SchoolLifeManager>()?.Interact();
        if(GUI.Button(new Rect(w-425,h-88,125,55),"ANSWER")) FindObjectOfType<SchoolLifeManager>()?.AnswerQuestion();
        GUI.Label(new Rect(w-330,h-30,320,25),"WASD / Arrows: Move   E: Interact");
    }
}
