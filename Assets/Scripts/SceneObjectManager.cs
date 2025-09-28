using UnityEngine;
using System.Linq;

public class SceneObjectManager : MonoBehaviour
{
    [Header("Root-Level Scene Objects")]
    public GameObject[] objects;

    [Header("Root-Level Scene Object Names")]
    public string[] objectNames;

    [Header("Objects to Ignore")]
    public GameObject[] ignoredObjects;

    [Header("Auto-Update Settings")]
    public bool autoUpdate = false;

    void Awake()
    {
        PopulateObjects();
    }

    void Update()
    {
        if (autoUpdate)
        {
            PopulateObjects();
        }
    }

    void Start()
    {
        MoveNPCToTarget("Female_NPC_1", "Female_NPC_2");
        TalkNPC("Female_NPC_1", "Hello there! I will go see the sphere now. Bye!");
        MoveNPCToTarget("Female_NPC_1", "Sphere");
    }

    /// <summary>
    /// Populates the root-level objects and names, ignoring objects in ignoredObjects.
    /// </summary>
    public void PopulateObjects()
    {
        var rootObjects = UnityEngine.SceneManagement.SceneManager
            .GetActiveScene()
            .GetRootGameObjects()
            .Where(go => go.activeInHierarchy)
            .Where(go => !IsIgnored(go))
            .ToArray();

        objects = rootObjects;
        objectNames = rootObjects.Select(go => go.name).ToArray();
    }

    private bool IsIgnored(GameObject go)
    {
        if (ignoredObjects == null || ignoredObjects.Length == 0)
            return false;

        return ignoredObjects.Contains(go);
    }

    /// <summary>
    /// Moves an NPC toward a target GameObject by their names.
    /// </summary>
    /// <param name="npcName">Name of the NPC GameObject</param>
    /// <param name="targetName">Name of the target GameObject</param>
    public void MoveNPCToTarget(string npcName, string targetName)
    {
        // Find NPC GameObject
        GameObject npcGO = objects.FirstOrDefault(go => go.name == npcName);
        if (npcGO == null)
        {
            Debug.LogWarning($"NPC '{npcName}' not found in scene objects.");
            return;
        }

        // Find target GameObject
        GameObject targetGO = objects.FirstOrDefault(go => go.name == targetName);
        if (targetGO == null)
        {
            Debug.LogWarning($"Target '{targetName}' not found in scene objects.");
            return;
        }

        // Get NPCController component
        var npcController = npcGO.GetComponent<NPCController>();
        if (npcController == null)
        {
            Debug.LogWarning($"NPC '{npcName}' does not have an NPCController component.");
            return;
        }

        // Move NPC to target position
        npcController.EnqueueMove(targetGO.transform.position);
    }

    /// <summary>
    /// Makes an NPC say a dialogue by name, using EnqueueTalk.
    /// </summary>
    public void TalkNPC(string npcName, string dialogue)
    {
        GameObject npcGO = objects.FirstOrDefault(go => go.name == npcName);
        if (npcGO == null)
        {
            Debug.LogWarning($"NPC '{npcName}' not found in scene objects.");
            return;
        }

        var npcController = npcGO.GetComponent<NPCController>();
        if (npcController == null)
        {
            Debug.LogWarning($"NPC '{npcName}' does not have an NPCController component.");
            return;
        }

        npcController.EnqueueTalk(dialogue, 5f);        
    }
}
