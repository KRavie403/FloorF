using UnityEngine;

public class RoomInterior : MonoBehaviour
{
    private const float FACING_YAW = 180f;
    private const float BACK_Z = 0.3f;
    private const float WALL_Z = 0.38f;

    private GameObject _furniture;
    private GameObject _dustCover;
    private GameObject _vase;
    private GameObject _garland;

    public void Init(RoomProps props, int variant)
    {
        _furniture = CreateGroup("Furniture");
        if (variant % 2 == 0)
        {
            Place(_furniture.transform, props.Bed, "Bed", new Vector3(0.42f, 0f, 0.1f), 0.55f, FACING_YAW);
            Place(_furniture.transform, props.Nightstand, "Nightstand", new Vector3(-0.12f, 0f, BACK_Z), 0.34f, FACING_YAW);
            Place(_furniture.transform, props.Lamp, "Lamp", new Vector3(-0.12f, 0.34f, BACK_Z), 0.3f, FACING_YAW);
        }
        else
        {
            Place(_furniture.transform, props.Bed2, "Bed", new Vector3(0.38f, 0f, 0.18f), 0.46f, FACING_YAW);
            Place(_furniture.transform, props.Armchair, "Armchair", new Vector3(-0.62f, 0f, BACK_Z), 0.52f, FACING_YAW + 20f);
        }

        if (variant % 3 == 0)
        {
            Place(_furniture.transform, props.Frame, "Frame", new Vector3(0.42f, 0.5f, WALL_Z), 0.4f, 0f);
        }

        _dustCover = CreateGroup("DustCover");
        Place(_dustCover.transform, props.DustSheet, "DustSheet", new Vector3(0.38f, 0f, 0.1f), 0.55f, FACING_YAW);

        _vase = CreateGroup("Vase");
        Place(_vase.transform, props.Vase, "FlowerVase", new Vector3(-0.78f, 0f, BACK_Z), 0.4f, FACING_YAW);

        _garland = CreateGroup("Garland");
        Place(_garland.transform, props.Garland, "Garland", new Vector3(0f, 1.12f, WALL_Z), 0.18f, FACING_YAW);

        SetState(true, false, false);
    }

    public void SetState(bool isOpen, bool isLoved, bool isCelebrating)
    {
        _furniture.SetActive(isOpen);
        _dustCover.SetActive(!isOpen);
        _vase.SetActive(isOpen && isLoved);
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
}
