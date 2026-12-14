using UnityEngine;
using UnityEngine.EventSystems;

// Handles tower placement and purchasing and selection and displaying tower ranges
public class TowerPlacement : MonoBehaviour
{
    public GameObject towerPrefab;
    public CurrencyManager currencyManager;

    private bool isPlacingTower = false;
    private bool canPlaceTower = false;

    private GameObject previewObject;
    private Renderer[] previewRenderers;

    public TowerUpgradeUI towerUpgradeUI;
    private TowerRangeIndicator selectedRangeIndicator;

    public int maxTowers = 15;
    private int towersPlaced = 0;

    // Handles player input for placing and canceling and selecting towers
    void Update()
    {
        // Ignore clicks on UI elements
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            if (!isPlacingTower)
                return;
        }

        if (isPlacingTower)
        {
            UpdatePreview();

            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
            }

            if (Input.GetMouseButtonDown(0) && canPlaceTower)
            {
                PlaceTower();
            }

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            SelectPlacedTower();
        }
    }

    // Creates a preview of the selected tower before placement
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

        TowerRangeIndicator rangeIndicator = previewObject.GetComponent<TowerRangeIndicator>();

        if (rangeIndicator != null)
        {
            rangeIndicator.ShowRange();
        }

        Collider[] colliders = previewObject.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        previewRenderers = previewObject.GetComponentsInChildren<Renderer>();
    }

    // Moves the preview with the mouse and checks whether placement is allowed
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

    // Changes the preview color to indicate whether placement is valid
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

    // Checks the tower limit and purchase cost before placing the tower
    void PlaceTower()
    {

        if (towersPlaced >= maxTowers)
        {
            Debug.Log("Maximum tower limit reached");
            CancelPlacement();
            return;
        }

        TowerStats towerStats = towerPrefab.GetComponent<TowerStats>();

        if (towerStats == null)
        {
            Debug.LogError("Tower prefab is missing TowerStats");
            return;
        }

        if (currencyManager.SpendMoney(towerStats.towerCost))
        {
            Instantiate(towerPrefab, previewObject.transform.position, towerPrefab.transform.rotation);
            towersPlaced++;

            CancelPlacement();
        }
        else
        {
            Debug.Log("Not enough money");
        }
    }

    // Cancels tower placement and removes the preview object
    void CancelPlacement()
    {
        isPlacingTower = false;

        if (previewObject != null)
            Destroy(previewObject);
    }

    // Finds and selects an existing tower so its upgrade panel and range appear
    void SelectPlacedTower()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            TowerStats tower = hit.collider.GetComponentInParent<TowerStats>();

            if (tower != null)
            {
                if (selectedRangeIndicator != null)
                    selectedRangeIndicator.HideRange();

                selectedRangeIndicator =
                    tower.GetComponent<TowerRangeIndicator>();

                if (selectedRangeIndicator != null)
                    selectedRangeIndicator.ShowRange();

                towerUpgradeUI.SelectTower(tower);
                return;
            }
        }

        DeselectTower();
    }

    // Hides the selected towers range and closes its upgrade panel
    void DeselectTower()
    {
        if (selectedRangeIndicator != null)
            selectedRangeIndicator.HideRange();

        selectedRangeIndicator = null;

        towerUpgradeUI.ClosePanel();
    }

}
