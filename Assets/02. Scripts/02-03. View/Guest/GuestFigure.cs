using UnityEngine;

public class GuestFigure : MonoBehaviour
{
    private const float FADE_SECONDS = 0.15f;
    private const float CAPSULE_SCALE = 0.32f;

    private static readonly Color CAPSULE_COLOR = new Color(0.25f, 0.42f, 0.75f);

    private Animator _animator;
    private EGuestPose _pose = EGuestPose.Idle;

    public void Init(GameObject model, Material material, RuntimeAnimatorController controller, float height)
    {
        if (model == null)
        {
            WorldFactory.CreateBlock(transform, "GuestCapsule", PrimitiveType.Capsule, new Vector3(0f, height / 2f, 0f), Vector3.one * CAPSULE_SCALE, CAPSULE_COLOR, false);
            return;
        }

        Transform wrapper = WorldFactory.CreateModel(transform, "GuestModel", model, Vector3.zero, height, 0f);
        if (material != null)
        {
            SetMaterial(wrapper, material);
        }

        _animator = wrapper.GetComponentInChildren<Animator>();
        if (_animator == null)
        {
            _animator = wrapper.GetChild(0).gameObject.AddComponent<Animator>();
        }

        _animator.runtimeAnimatorController = controller;
        _animator.applyRootMotion = false;
        _animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
    }

    public void SetPose(EGuestPose pose)
    {
        if (_pose == pose)
        {
            return;
        }

        _pose = pose;
        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            _animator.CrossFadeInFixedTime(pose.ToString(), FADE_SECONDS);
        }
    }

    public void SetYaw(float yaw)
    {
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
    }

    private static void SetMaterial(Transform root, Material material)
    {
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = material;
            }

            renderer.sharedMaterials = materials;
        }
    }
}
