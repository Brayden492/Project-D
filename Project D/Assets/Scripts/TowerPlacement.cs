using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    public GameObject towerPrefab;
    public CurrencyManager currencyManager;

    private bool isPlacingTower = false;
    private bool canPlaceTower = false;

    private GameObject previewObject;
    private Renderer[] previewRenderers;

    void Update()
    {
        if (!isPlacingTower)
            return;

        UpdatePreview();

        // Right-click cancels placement
        if (Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
        }

        // Left-click attempts to place the tower
        if (Input.GetMouseButtonDown(0) && canPlaceTower)
        {
            PlaceTower();
        }
    }

    public void SelectTower(GameObject selectedTower)
    {
        if (previewObject != null)
            Destroy(previewObject);

        towerPrefab = selectedTower;
        isPlacingTower = true;

        previewObject = Instantiate(towerPrefab);

        TowerAttack towerAttack = previewObject.GetComponent<TowerAttack>();

        if (towerAttack != null)
        {
            towerAttack.enabled = false;
        }

        Collider[] colliders = previewObject.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();
    }

    void UpdatePreview()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            previewObject.transform.position = hit.point;

            canPlaceTower = hit.collider.CompareTag("BuildableGround");

            UpdatePreviewColor(canPlaceTower);
        }
        else
        {
            canPlaceTower = false;
        }
    }

    void UpdatePreviewColor(bool valid)
    {
        Color previewColor = valid
            ? new Color(0f, 1f, 0f, 0.5f)
            : new Color(1f, 0f, 0f, 0.5f);

        foreach (Renderer rend in previewRenderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", previewColor);

                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", previewColor);
            }
        }
    }

    void PlaceTower()
    {
        TowerStats towerStats = towerPrefab.GetComponent<TowerStats>();

        if (towerStats == null)
        {
            Debug.LogError("Tower prefab is missing TowerStats!");
            return;
        }

        if (currencyManager.SpendMoney(towerStats.towerCost))
        {
            Instantiate(
                towerPrefab,
                previewObject.transform.position,
                towerPrefab.transform.rotation
            );

            CancelPlacement();
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }

    void CancelPlacement()
    {
        isPlacingTower = false;

        if (previewObject != null)
            Destroy(previewObject);
    }
}
