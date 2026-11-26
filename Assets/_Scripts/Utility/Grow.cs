using UnityEngine;
using System.Collections;

public class Grow : MonoBehaviour
{
    public bool GowOnEnable = false;
    public float SizeMultiplier = 0.05f;

    private void OnEnable()
    {
        if (GowOnEnable)
        {
            StartCoroutine(GrowToSize(1.0f));
        }
    }


    private void FixedUpdate()
    {
        if (!GowOnEnable)
        {
            GrowObject();
        }
    }

    private IEnumerator GrowToSize(float desiredSize)
    {
        transform.localScale = Vector3.zero;
        Vector3 targetScale = new Vector3(desiredSize, desiredSize, desiredSize);
        while (transform.localScale.x < desiredSize)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, targetScale, SizeMultiplier * Time.deltaTime);
            yield return null;
        }
    }

    private void GrowObject()
    {
        transform.localScale += Vector3.one * SizeMultiplier;
    }
}
