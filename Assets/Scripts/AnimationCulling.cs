using UnityEngine;

public class AnimationCulling : MonoBehaviour
{
    private Animator anim;
    private Renderer rend;
    private Renderer[] childRends;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rend = GetComponent<Renderer>();

        if (rend == null)
            childRends = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (anim == null) return;

        bool visible = false;

        if (rend != null)
        {
            visible =
                GeometryUtility.TestPlanesAABB(
                    GeometryUtility.CalculateFrustumPlanes(Camera.main),
                    rend.bounds
                );
        }
        else if (childRends != null && childRends.Length > 0)
        {
            Bounds combinedBounds = childRends[0].bounds;

            for (int i = 1; i < childRends.Length; i++)
            {
                combinedBounds.Encapsulate(childRends[i].bounds);
            }

            visible =
                GeometryUtility.TestPlanesAABB(
                    GeometryUtility.CalculateFrustumPlanes(Camera.main),
                    combinedBounds
                );
        }

        anim.enabled = visible;
    }
}