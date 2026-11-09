using UnityEngine;

public class RoomInterior : MonoBehaviour
{
    private const float FACING_YAW = 180f;
    private const float BACK_Z = 0.3f;
    private const float WALL_Z = 0.38f;
    private const float RUG_THICKNESS = 0.02f;
    private const float NIGHTSTAND_HEIGHT = 0.34f;
    private const float DESK_HEIGHT = 0.3f;
    private const float DESK_Z = 0.27f;
    private const float VASE_HEIGHT = 0.2f;
    private const float FRAME_Y = 0.72f;

    private static readonly Vector3 NO_VASE_SPOT = new Vector3(-99f, -99f, -99f);
    private static readonly Vector3 RUG_SIZE = new Vector3(0.95f, RUG_THICKNESS, 0.55f);
    private static readonly Vector3 CARPET_SIZE = new Vector3(1.7f, RUG_THICKNESS, 0.32f);
    private static readonly Vector3 CARPET_ROTATION = new Vector3(0f, 90f, 0f);
    private static readonly Vector3 BOARDED_DOOR_SIZE = new Vector3(0.5f, 0.95f, 0.08f);

    private GameObject _furniture;
    private GameObject _dustCover;
    private GameObject _vase;
    private GameObject _garland;
    private GameObject _boardedDoor;
    private GameObject _carpet;

    public void Init(RoomProps props, int variant)
    {
        _furniture = CreateGroup("Furniture");
        Transform furniture = _furniture.transform;
        Vector3 vaseSpot = NO_VASE_SPOT;
        int layout = variant % 4;
        if (layout == 0 || layout == 2)
        {
            Place(furniture, props.Bed, "Bed", new Vector3(0.48f, 0f, 0.1f), 0.55f, FACING_YAW);
            Place(furniture, props.Nightstand, "Nightstand", new Vector3(-0.18f, 0f, BACK_Z), NIGHTSTAND_HEIGHT, FACING_YAW);
            Place(furniture, props.Lamp, "Lamp", new Vector3(-0.29f, NIGHTSTAND_HEIGHT, BACK_Z), 0.28f, FACING_YAW);
            vaseSpot = new Vector3(-0.06f, NIGHTSTAND_HEIGHT, BACK_Z);
        }
        else if (layout == 1)
        {
            Place(furniture, props.Bed, "Bed", new Vector3(0.48f, 0f, 0.1f), 0.55f, FACING_YAW);
            Place(furniture, props.Desk, "Desk", new Vector3(-0.42f, 0f, DESK_Z), DESK_HEIGHT, FACING_YAW);
            Place(furniture, props.Lamp, "Lamp", new Vector3(-0.66f, DESK_HEIGHT, DESK_Z), 0.26f, FACING_YAW);
            vaseSpot = new Vector3(-0.2f, DESK_HEIGHT, DESK_Z);
        }
        else
        {
            Place(furniture, props.Bed2, "Bed", new Vector3(0.32f, 0f, 0.18f), 0.46f, FACING_YAW);
            Place(furniture, props.Armchair, "Armchair", new Vector3(-0.7f, 0f, BACK_Z), 0.5f, FACING_YAW + 20f);
        }

        if (variant % 3 == 0)
        {
            Place(furniture, props.Frame, "Frame", new Vector3(0.48f, FRAME_Y, WALL_Z), 0.34f, 0f);
        }

        if (variant % 3 != 1)
        {
            PlaceFitted(furniture, props.Rug, "Rug", new Vector3(0.05f, 0f, 0.05f), RUG_SIZE);
        }

        bool hasVaseSpot = vaseSpot != NO_VASE_SPOT;
        if (hasVaseSpot && variant % 5 == 2)
        {
            Place(furniture, props.Vase, "DecorVase", vaseSpot, VASE_HEIGHT, FACING_YAW);
        }

        _dustCover = CreateGroup("DustCover");
        Place(_dustCover.transform, props.DustSheet, "DustSheet", new Vector3(0.38f, 0f, 0.1f), 0.55f, FACING_YAW);

        _boardedDoor = CreateGroup("BoardedDoor");
        PlaceFitted(_boardedDoor.transform, props.BoardedDoor, "BoardedDoor", new Vector3(-0.45f, 0f, WALL_Z), BOARDED_DOOR_SIZE);

        _vase = CreateGroup("Vase");
        if (hasVaseSpot && variant % 5 != 2)
        {
            Place(_vase.transform, props.Vase, "FlowerVase", vaseSpot, VASE_HEIGHT, FACING_YAW);
        }

        _carpet = CreateGroup("Carpet");
        PlaceFitted(_carpet.transform, props.Carpet, "Carpet", new Vector3(0f, 0f, -0.25f), CARPET_SIZE, CARPET_ROTATION);

        _garland = CreateGroup("Garland");
        Place(_garland.transform, props.Garland, "Garland", new Vector3(0f, 1.12f, WALL_Z), 0.18f, FACING_YAW);

        SetState(true, false, false, false);
    }

    public void SetState(bool isOpen, bool isLoved, bool isCelebrating, bool isAbandoned)
    {
        _furniture.SetActive(isOpen);
        _dustCover.SetActive(!isOpen);
        _boardedDoor.SetActive(!isOpen && isAbandoned);
        _vase.SetActive(isOpen && isLoved);
        _carpet.SetActive(isLoved);
        _garland.SetActive(isOpen && isCelebrating);
    }

    private GameObject CreateGroup(string name)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(transform, false);
        return group;
    }

    private static void Place(Transform parent, GameObject model, string name, Vector3 bottomCenter, float height, float yaw)
    {
        if (model == null)
        {
            return;
        }

        WorldFactory.CreateModel(parent, name, model, bottomCenter, height, yaw);
    }

    private static void PlaceFitted(Transform parent, GameObject model, string name, Vector3 bottomCenter, Vector3 size)
    {
        if (model == null)
        {
            return;
        }

        PlaceFitted(parent, model, name, bottomCenter, size, model.transform.localEulerAngles + new Vector3(0f, FACING_YAW, 0f));
    }

    private static void PlaceFitted(Transform parent, GameObject model, string name, Vector3 bottomCenter, Vector3 size, Vector3 rotation)
    {
        if (model == null)
        {
            return;
        }

        WorldFactory.CreateModelFitted(parent, name, model, bottomCenter, size, rotation);
    }
}
