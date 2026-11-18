using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class BuilManager : MonoBehaviour
{
    
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UIManager uiManager;

    private GameObject _selectedTurret;
    private TurretSupport _hoveredSupport;
    
    private void Update()
    {
        if (Mouse.current == null) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            SetHoveredSupport(null);
            return;
        }
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        TurretSupport support = null;
        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            support = hit.collider.GetComponent<TurretSupport>();
        }
        SetHoveredSupport(support);
        if (_hoveredSupport != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Build(_hoveredSupport);
        }
        
    }
    private void SetHoveredSupport(TurretSupport newSupport)
    {
        if (newSupport == _hoveredSupport) return;
        if (_hoveredSupport != null)
        {
            _hoveredSupport.StopHover();
        }
        _hoveredSupport = newSupport;
        if (_hoveredSupport != null)
        {
            _hoveredSupport.Hover();
        }
    }
    public void SelectTurret(GameObject prefab)
    {
        _selectedTurret = prefab;
        Turret turret = prefab.GetComponent<Turret>();
        uiManager.ShowMessage(turret.GetName() + " sélectionnée (" + turret.GetCost() + " $)");
    }
    private void Build(TurretSupport support)
    {
        if (_selectedTurret == null)
        {
            uiManager.ShowMessage("Choisis d'abord une tourelle !");
            return;
        }
        if (support.HasTurret())
        {
            uiManager.ShowMessage("Il y a déjà une tourelle ici !");
            return;
        }
        Turret turret = _selectedTurret.GetComponent<Turret>();
        if (gameManager.Spend(turret.GetCost()) == false)
        {
            uiManager.ShowMessage("Pas assez d'argent !");
            return;
        }
        support.BuildTurret(_selectedTurret);
        support.Hover(); 
    }
}
