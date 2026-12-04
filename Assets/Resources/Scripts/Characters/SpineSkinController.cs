using UnityEngine;
using Spine;
using Spine.Unity;

public class SpineSkinController : MonoBehaviour
{
    public SkeletonAnimation spine;

    [Header("Skin")]
    public string defaultSkin = "";

    void Awake()
    {
        if (spine == null)
            spine = GetComponent<SkeletonAnimation>();
    }

    public void ChangeSkin(string skinName)
    {
        if (spine == null || spine.Skeleton == null)
            return;

        Skin skin = spine.Skeleton.Data.FindSkin(skinName);

        if (skin == null)
        {
            Debug.LogWarning(
                name + ": Skin not found: " + skinName
            );
            return;
        }

        spine.Skeleton.SetSkin(skin);
        spine.Skeleton.SetSlotsToSetupPose();

        spine.AnimationState.Apply(spine.Skeleton);

        Debug.Log(name + " changed skin to " + skinName);
    }

    public void ResetSkin()
    {
        ChangeSkin(defaultSkin);
    }
}