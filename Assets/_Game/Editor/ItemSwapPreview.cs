using UnityEditor;
using UnityEngine;

public static class ItemSwapPreview
{
    private const string Menu = "Tools/Chaos Arena/Test Item Swap";

    [MenuItem(Menu, true)]
    private static bool CanPreview() => Application.isPlaying && FloorManager.Instance != null &&
        FloorManager.CurrentRoom?.Node.type == RoomType.Start && Time.timeScale > 0f;

    [MenuItem(Menu)]
    private static void Preview()
    {
        var player = FloorManager.Player;
        var run = GameManager.Instance;
        foreach (var item in LootPool.Shared.ChestItems(run))
        {
            if (run.PlayerInventory.Full)
            {
                LootPool.Shared.Spawn(item, player.position + Vector3.down * 0.8f);
                return;
            }
            LootPool.Shared.Spawn(item, player.position).GetComponent<InteractablePickup>().Interact(player.gameObject);
        }
    }
}
