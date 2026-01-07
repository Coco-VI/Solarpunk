using UnityEngine;

public class PlantGrowing : MonoBehaviour
{
    public GameObject[] stages;
    public float timeBetweenStages = 5f;

    private int currentStage = 0;
    private float timer = 0f;

    void Awake()
    {
        Debug.Log("PLANT GROWING AWAKE " + gameObject.name);
    }

    void Start()
    {
        Debug.Log("Stages length = " + stages.Length);

        for (int i = 0; i < stages.Length; i++)
        {
            Debug.Log("Stage " + i + " = " + stages[i].name);
            stages[i].SetActive(i == 0);
        }

        currentStage = 0;
        timer = 0f;
    }


    void Update()
    {
        if (currentStage >= stages.Length - 1)
            return;

        timer += Time.deltaTime;

        if (timer >= timeBetweenStages)
        {
            stages[currentStage].SetActive(false);
            currentStage++;
            stages[currentStage].SetActive(true);
            timer = 0f;
        }
        Debug.Log("Update PlantGrowing");
    }

    public int GetCurrentStage()
    {
        return currentStage + 1; // Stage 1,2,3...
    }

    public bool IsFullyGrown()
    {
        return currentStage == stages.Length - 1;
    }

}
