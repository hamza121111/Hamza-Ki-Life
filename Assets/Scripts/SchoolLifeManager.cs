using UnityEngine;
using System.Collections.Generic;

// Creates a playable school day with classroom NPCs, teachers, lessons, bell schedule and levels.
public class SchoolLifeManager : MonoBehaviour
{
    public static SchoolLifeManager Instance;
    public static string SchoolStatus = "Morning assembly";
    public static string Lesson = "Welcome to Dar-e-Arqam";
    public static int Level = 1;
    public static int CompletedLessons = 0;

    readonly List<GameObject> spawned = new List<GameObject>();
    Transform player;
    float clock;
    int phase;
    bool lessonStarted;
    bool lessonCompleted;

    readonly string[] phases = { "Assembly", "Period 1", "Break Time", "Period 2", "Sports / Free Time", "School Dispersal" };
    readonly string[] subjects = { "English", "Mathematics", "Science", "Computer Studies", "Urdu" };

    void Awake() { Instance = this; }
    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
        SpawnSchoolLife();
        UpdateStatus();
        MissionManager.SetMessage("Level 1: Go to the school assembly ground.");
    }

    void Update()
    {
        clock += Time.deltaTime;
        // A complete school day lasts about 9 real minutes in this prototype.
        int nextPhase = Mathf.Min(5, Mathf.FloorToInt(clock / 90f));
        if (nextPhase != phase) { phase = nextPhase; UpdateStatus(); }
        if (Input.GetKeyDown(KeyCode.E)) Interact();
    }

    void UpdateStatus()
    {
        SchoolStatus = phases[phase];
        if (phase == 0) Lesson = "Morning assembly: line up with students.";
        else if (phase == 1 || phase == 3) Lesson = "Teacher is teaching " + subjects[(phase / 2) % subjects.Length] + ".";
        else if (phase == 2) Lesson = "Break time: meet Efham and Mubasher.";
        else if (phase == 4) Lesson = "Sports and playground activities.";
        else Lesson = "School day finished. Head to the school gate.";
    }

    public void Interact()
    {
        if (!player) return;
        float dAssembly = Vector3.Distance(player.position, new Vector3(0, 0, 11));
        float dClass = Vector3.Distance(player.position, new Vector3(-15, 0, 3));
        float dFriends = Vector3.Distance(player.position, new Vector3(5, 0, 2));
        if (phase == 0 && dAssembly < 18f)
        {
            MissionManager.SetMessage("Assembly complete! Go to Class 1.");
            clock = 90f; phase = 1; UpdateStatus(); return;
        }
        if ((phase == 1 || phase == 3) && dClass < 16f)
        {
            if (!lessonStarted)
            {
                lessonStarted = true;
                MissionManager.SetMessage("Lesson started: listen to the teacher and answer the question.");
                Lesson = "Teacher: What is 5 + 7? Press ANSWER to respond.";
            }
            else if (!lessonCompleted)
                MissionManager.SetMessage("Answer the teacher's question using the ANSWER button.");
            return;
        }
        if (phase == 2 && dFriends < 16f)
        {
            MissionManager.SetMessage("You met Efham and Mubasher. Break-time mission completed!");
            CompletedLessons++; Level = Mathf.Max(Level, 2); return;
        }
        if (phase == 5)
            MissionManager.SetMessage("School chapter complete! Next: explore the village or travel to college.");
        else
            MissionManager.SetMessage("Move closer to the assembly area, classroom or your friends, then press INTERACT.");
    }

    public void AnswerQuestion()
    {
        if (!lessonStarted) { MissionManager.SetMessage("First go to the classroom and press INTERACT."); return; }
        if (lessonCompleted) { MissionManager.SetMessage("This lesson is already completed. Explore the school."); return; }
        lessonCompleted = true;
        CompletedLessons++;
        Level = Mathf.Max(Level, CompletedLessons + 1);
        MissionManager.SetMessage("Correct! Lesson completed. You reached Level " + Level + ".");
        Lesson = "Well done! Lesson completed.";
    }

    void SpawnSchoolLife()
    {
        // Assembly lines in front of the school
        for (int i = 0; i < 16; i++)
        {
            float x = -10f + (i % 8) * 2.8f;
            float z = 5f + (i / 8) * 2.4f;
            MakePerson("Student " + (i + 1), false, new Vector3(x, 0, z), new Vector3(-8,0,5), new Vector3(8,0,5), new Vector3(8,0,9), new Vector3(-8,0,9));
        }
        // Classroom pupils seated in rows, plus a teacher near the board.
        for (int i = 0; i < 12; i++)
        {
            float x = -22f + (i % 4) * 2.8f;
            float z = -1f + (i / 4) * 2.6f;
            MakePerson("Class Student " + (i + 1), false, new Vector3(x, 0, z), new Vector3(x,0,z), new Vector3(x+.15f,0,z));
        }
        MakePerson("Class Teacher", true, new Vector3(-15,0,9), new Vector3(-15,0,9), new Vector3(-14,0,9));
        // More campus population walking around paths.
        for (int i = 0; i < 10; i++)
        {
            float x = Random.Range(-28f, 28f), z = Random.Range(-13f, 12f);
            MakePerson("Campus Student " + (i + 1), false, new Vector3(x,0,z),
                new Vector3(-27,0,-13), new Vector3(27,0,-13), new Vector3(27,0,12), new Vector3(-27,0,12));
        }
        MakePerson("Teacher A", true, new Vector3(12,0,4), new Vector3(12,0,4), new Vector3(14,0,4), new Vector3(14,0,8));
        MakePerson("Teacher B", true, new Vector3(-4,0,13), new Vector3(-4,0,13), new Vector3(4,0,13));
        MakePerson("Efham", false, new Vector3(3,0,1), new Vector3(3,0,1), new Vector3(5,0,1), new Vector3(5,0,3));
        MakePerson("Mubasher", false, new Vector3(7,0,1), new Vector3(7,0,1), new Vector3(9,0,1), new Vector3(9,0,3));
    }

    void MakePerson(string n, bool teacher, Vector3 pos, params Vector3[] path)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = n;
        body.transform.position = pos + Vector3.up * 0.95f;
        body.transform.localScale = teacher ? new Vector3(.78f,1.05f,.78f) : new Vector3(.68f,.92f,.68f);
        var mat = new Material(Shader.Find("Standard"));
        mat.color = teacher ? new Color(.16f,.20f,.29f) : new Color(.16f,.32f,.68f);
        body.GetComponent<Renderer>().material = mat;
        // NPCs are visual-only so they do not obstruct the player controller.
        Collider col = body.GetComponent<Collider>();
        if (col) Destroy(col);
        var npc = body.AddComponent<SchoolNPC>();
        npc.characterName = n; npc.isTeacher = teacher; npc.route = path;
        npc.moveSpeed = teacher ? .75f : Random.Range(.65f,1.25f);
        spawned.Add(body);
    }
}
