using UnityEngine;
using EzySlice;

public class Cut : MonoBehaviour
{
    public Collider blade;
    public AudioSource cutSound;
    public AudioClip cutClip;
    public float minScaleFactor = 0.6f; // минимальный коэффициент уменьшения размера после разреза

    private void OnCollisionEnter(Collision collision)
    {
        GameObject target = collision.gameObject;

        if (!target.CompareTag("Cuttable")) return;

        // звук
        if (cutSound != null && cutClip != null)
            cutSound.PlayOneShot(cutClip);

        // счётчик разрезов
        SliceCount sc = target.GetComponent<SliceCount>();
        if (sc == null)
        {
            sc = target.AddComponent<SliceCount>();
            sc.count = 0;
        }

        if (sc.count >= 2)
            return;

        sc.count++;

        ContactPoint contact = collision.contacts[0];
        Vector3 planePosition = contact.point;

        // добавляем случайное смещение плоскости и вращение
        Vector3 planeNormal = Vector3.Cross(blade.transform.forward, Vector3.up).normalized;
        planeNormal += new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f));
        planeNormal.Normalize();

        Material mat = target.GetComponent<Renderer>()?.material
                       ?? new Material(Shader.Find("Standard"));

        SlicedHull sliced = target.Slice(planePosition, planeNormal, mat);

        if (sliced != null)
        {
            GameObject upper = sliced.CreateUpperHull(target, mat);
            GameObject lower = sliced.CreateLowerHull(target, mat);

            CopyTransform(target.transform, upper.transform);
            CopyTransform(target.transform, lower.transform);

            // уменьшаем размер разрезанных частей
            float scaleFactorUpper = Random.Range(minScaleFactor, 0.95f);
            float scaleFactorLower = Random.Range(minScaleFactor, 0.95f);
            upper.transform.localScale *= scaleFactorUpper;
            lower.transform.localScale *= scaleFactorLower;

            AddPhysics(upper);
            AddPhysics(lower);

            upper.AddComponent<SliceCount>().count = sc.count;
            lower.AddComponent<SliceCount>().count = sc.count;

            Destroy(target);
        }
    }

    private void AddPhysics(GameObject obj)
    {
        MeshCollider mc = obj.AddComponent<MeshCollider>();
        mc.convex = true;
        obj.AddComponent<Rigidbody>();
    }

    private void CopyTransform(Transform from, Transform to)
    {
        to.position = from.position;
        to.rotation = from.rotation;
        to.localScale = from.localScale;
    }
}

public class SliceCount : MonoBehaviour
{
    public int count = 0;
}
