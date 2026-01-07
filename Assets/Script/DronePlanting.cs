using UnityEngine;
using UnityEngine.InputSystem;

public class DronePlanting : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            TryPlant();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            TryHarvest();
    }

    void TryPlant()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 10f))
        {
            FieldCell cell = hit.collider.GetComponentInParent<FieldCell>();
            if (cell != null)
                cell.Plant();
        }
    }

    void TryHarvest()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 10f))
        {
            FieldCell cell = hit.collider.GetComponentInParent<FieldCell>();
            if (cell != null && cell.IsPlanted)
            {
                int stage = cell.Harvest();
                GameManager.Instance.AddScore(stage);
            }
        }
    }

}
