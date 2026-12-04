using UnityEngine;

public class BallPickup : MonoBehaviour
{
    public float pickupRadius = 2.2f;
    public KeyCode dropKey = KeyCode.Space;

    private Transform storageAnchor;
    private bool stored;

    private void Start()
    {
        GameObject anchor = GameObject.Find("StorageAnchor");
        if (anchor != null)
        {
            storageAnchor = anchor.transform;
        }
    }

    private void Update()
    {
        if (stored)
        {
            if (Input.GetKeyDown(dropKey))
            {
                Drop();
            }
            return;
        }

        if (storageAnchor == null)
        {
            return;
        }

        if (Vector3.Distance(transform.position, storageAnchor.position) <= pickupRadius)
        {
            Store();
        }
    }

    private void Store()
    {
        stored = true;
        transform.SetParent(storageAnchor);

        int slot = storageAnchor.childCount - 1;
        transform.localPosition = new Vector3(
            Random.Range(-0.3f, 0.3f),
            0.35f + slot * 0.45f,
            Random.Range(-0.25f, 0.25f));
        transform.localRotation = Quaternion.identity;
    }

    private void Drop()
    {
        stored = false;
        transform.SetParent(null);

        Vector3 dropPos = storageAnchor.position;
        if (storageAnchor.parent != null)
        {
            dropPos -= storageAnchor.parent.forward * 1.5f;
        }
        dropPos.y = 0.4f;
        transform.position = dropPos;
        transform.rotation = Quaternion.identity;
    }
}
