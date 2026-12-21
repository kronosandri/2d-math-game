using UnityEngine;

public class FormulaNote : Interactable
{
    [Header("Formula Setup")]
    
    public string formulaTitle; 

    public override void Interact(PlayerInteract player)
    {
        
        NotebookManager.Instance.UnlockExistingFormula(formulaTitle);
        
       
        Destroy(gameObject); 
    }
}
