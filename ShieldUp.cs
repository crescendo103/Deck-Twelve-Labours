using UnityEngine;

[CreateAssetMenu(menuName = "Game/ItemUse/PlayerShieldUp")]
public class ShieldUp : ItemUseAction
{
    [SerializeField] private int ShieldAmount = 2; //수치 조절

    public override void Execute()
    {
        ItemUseManager.SetPlayerShieldAmount(ShieldAmount);
        Debug.Log("쉴드 Up");
    }
}
