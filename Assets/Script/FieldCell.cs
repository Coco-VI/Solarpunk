using UnityEngine;

public class FieldCell : MonoBehaviour
{
    public GameObject plantPrefab;

    private GameObject currentPlant;
    private PlantGrowing plantGrowing;

    public bool IsPlanted => currentPlant != null;

    public void Plant()
    {
        if (IsPlanted) return;

        Vector3 spawnPos = transform.position + Vector3.up * 0.1f;

        currentPlant = Instantiate(
            plantPrefab,
            spawnPos,
            Quaternion.identity
        );

        currentPlant.transform.localScale = Vector3.one;

        currentPlant.transform.SetParent(transform, true); 

        plantGrowing = currentPlant.GetComponent<PlantGrowing>();
    }


    public int Harvest()
    {
        if (!IsPlanted || plantGrowing == null)
            return 0;

        int stage = plantGrowing.GetCurrentStage();

        Destroy(currentPlant);
        currentPlant = null;
        plantGrowing = null;

        return stage;
    }
}
