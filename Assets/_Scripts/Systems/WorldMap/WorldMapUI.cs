using UnityEngine;

// Click a room to select it, then press Confirm. Confirm is assigned on the button in the inspector.
public class WorldMapUI : Singleton<WorldMapUI>
{
    private MapRoomView selectedView;
    private MapRoomView confirmedView;

    public void SelectRoom(MapRoomView view)
    {
        if (view == null || view.Room == null)
        {
            return;
        }

        if (selectedView != null)
        {
            selectedView.SetSelected(false);
        }

        selectedView = view;
        selectedView.SetSelected(true);
        RunLocationSelected(view.Room.Location);
    }

    // Assigned to ConfirmButton in the inspector.
    public void OnConfirmClicked()
    {
        if (selectedView == null || selectedView.Room == null)
        {
            return;
        }

        // Confirming the same room again would draw a second encounter from the queue.
        if (selectedView == confirmedView)
        {
            return;
        }

        confirmedView = selectedView;

        switch (selectedView.Room.Location)
        {
            case MapLocation.MONSTER:
                OnMonsterConfirmed();
                break;
            case MapLocation.ELITE:
                OnEliteConfirmed();
                break;
            case MapLocation.BOSS:
                OnBossConfirmed();
                break;
            case MapLocation.TREASURE:
                OnTreasureConfirmed();
                break;
            case MapLocation.TOWN:
                OnTownConfirmed();
                break;
            case MapLocation.SHOP:
                OnShopConfirmed();
                break;
            case MapLocation.EVENT:
                OnEventConfirmed();
                break;
        }
    }

    private void RunLocationSelected(MapLocation location)
    {
        switch (location)
        {
            case MapLocation.MONSTER:
                OnMonsterSelected();
                break;
            case MapLocation.ELITE:
                OnEliteSelected();
                break;
            case MapLocation.BOSS:
                OnBossSelected();
                break;
            case MapLocation.TREASURE:
                OnTreasureSelected();
                break;
            case MapLocation.TOWN:
                OnTownSelected();
                break;
            case MapLocation.SHOP:
                OnShopSelected();
                break;
            case MapLocation.EVENT:
                OnEventSelected();
                break;
        }
    }

    public void OnMonsterSelected()
    {
        // Monster Selected
        Debug.Log("Monster Selected");
    }

    public void OnEliteSelected()
    {
        // Elite Selected
        Debug.Log("Elite Selected");
    }

    public void OnBossSelected()
    {
        // Boss Selected
        Debug.Log("Boss Selected");
    }

    public void OnTreasureSelected()
    {
        // Treasure Selected
        Debug.Log("Treasure Selected");
    }

    public void OnTownSelected()
    {
        // Town Selected
        Debug.Log("Town Selected");
    }

    public void OnShopSelected()
    {
        // Shop Selected
        Debug.Log("Shop Selected");
    }

    public void OnEventSelected()
    {
        // Event Selected
        Debug.Log("Event Selected");
    }

    public void OnMonsterConfirmed()
    {
        // Monster Confirmed
        Debug.Log("Monster Confirmed");
        DrawMonsterEncounter();
    }

    public void OnEliteConfirmed()
    {
        // Elite Confirmed
        Debug.Log("Elite Confirmed");
        DrawEliteEncounter();
    }

    public void OnBossConfirmed()
    {
        // Boss Confirmed
        Debug.Log("Boss Confirmed");
    }

    public void OnTreasureConfirmed()
    {
        // Treasure Confirmed
        Debug.Log("Treasure Confirmed");
        DrawTreasurePerk();
    }

    public void OnTownConfirmed()
    {
        // Town Confirmed
        Debug.Log("Town Confirmed");
    }

    public void OnShopConfirmed()
    {
        // Shop Confirmed
        Debug.Log("Shop Confirmed");
    }

    public void OnEventConfirmed()
    {
        // Event Confirmed
        Debug.Log("Event Confirmed");
        DrawEventPrefab();
    }

    // Takes the next monster encounter from the act queues. The first draws come from the easy pool.
    private void DrawMonsterEncounter()
    {
        if (EncounterOrderSystem.Instance == null)
        {
            Debug.LogError("EncounterOrderSystem is missing.");
            return;
        }

        CombatEncounterData encounter = EncounterOrderSystem.Instance.DrawMonsterEncounter();
        if (encounter != null)
        {
            Debug.Log("Monster Encounter: " + encounter.name + ". XP: " + EncounterOrderSystem.Instance.CurrentXpReward + ". Gold: " + EncounterOrderSystem.Instance.CurrentGoldReward + ".");
        }
    }

    private void DrawEliteEncounter()
    {
        if (EncounterOrderSystem.Instance == null)
        {
            Debug.LogError("EncounterOrderSystem is missing.");
            return;
        }

        CombatEncounterData encounter = EncounterOrderSystem.Instance.DrawEliteEncounter();
        if (encounter != null)
        {
            Debug.Log("Elite Encounter: " + encounter.name + ". XP: " + EncounterOrderSystem.Instance.CurrentXpReward + ". Gold: " + EncounterOrderSystem.Instance.CurrentGoldReward + ".");
        }
    }

    private void DrawTreasurePerk()
    {
        if (EncounterOrderSystem.Instance == null)
        {
            Debug.LogError("EncounterOrderSystem is missing.");
            return;
        }

        PerkData perk = EncounterOrderSystem.Instance.DrawTreasurePerk();
        if (perk != null)
        {
            Debug.Log("Treasure Perk: " + perk.name);
        }
    }

    private void DrawEventPrefab()
    {
        if (EncounterOrderSystem.Instance == null)
        {
            Debug.LogError("EncounterOrderSystem is missing.");
            return;
        }

        GameObject eventPrefab = EncounterOrderSystem.Instance.DrawEventPrefab();
        if (eventPrefab != null)
        {
            Debug.Log("Event Prefab: " + eventPrefab.name);
        }
    }
}
