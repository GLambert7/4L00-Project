using UnityEngine;

public class CoralPuzzleManager : MonoBehaviour
{
    [SerializeField] private BlockChecker[] blockCheckLocations;

    [SerializeField] private GameObject[] puzzleEndObjects;

    private bool puzzleComplete;

    private void Awake()
    {
        foreach (GameObject obj in puzzleEndObjects)
        {
            obj.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        foreach (BlockChecker check in blockCheckLocations)
        {
            puzzleComplete = true;
            puzzleComplete = check.blockFound;
            if (!puzzleComplete) break;
        }

        if (puzzleComplete)
        {
            foreach (GameObject obj in puzzleEndObjects)
            {
                obj.SetActive(true);
            }
        }
    }
}
