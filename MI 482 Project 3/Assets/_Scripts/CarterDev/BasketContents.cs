using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRI 3.x. On XRI 2.x, delete this line.

/// <summary>
/// Locks objects inside a basket once they've landed in it. They stay put no matter
/// how the basket is moved or turned. If a caught object has an XRGrabInteractable,
/// grabbing it with a hand takes it back out.
///
/// Setup:
///  1. Create a child of the basket called "ContentsZone".
///  2. Add a Box or Capsule Collider that fills the INSIDE of the basket, below the rim.
///     (This script turns on Is Trigger for you.)
///  3. Add this script to ContentsZone and set Catch Layers to your ball's layer.
/// </summary>
[RequireComponent(typeof(Collider))]
public class BasketContents : MonoBehaviour
{
    [Tooltip("Only Rigidbodies on these layers get caught.")]
    public LayerMask catchLayers = ~0;

    [Tooltip("Only catch objects moving slower than this relative to the basket (m/s). " +
             "Raise it (e.g. 100) to catch the instant something enters.")]
    public float captureMaxSpeed = 1.5f;

    class Held
    {
        public Rigidbody rb;
        public Transform originalParent;
        public bool wasKinematic;
        public RigidbodyInterpolation interpolation;
        public XRGrabInteractable grab;
        public UnityAction<SelectEnterEventArgs> onGrabbed;
        public UnityAction<SelectExitEventArgs> onDropped;
    }

    readonly Dictionary<Rigidbody, Held> _held = new Dictionary<Rigidbody, Held>();
    readonly Dictionary<Rigidbody, Held> _grabbedOut = new Dictionary<Rigidbody, Held>(); // in a hand, waiting for release
    readonly List<Rigidbody> _scratch = new List<Rigidbody>();

    Rigidbody _basketRb;
    Collider[] _basketColliders;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        _basketRb = GetComponentInParent<Rigidbody>();
        if (_basketRb == null)
        {
            Debug.LogError("[BasketContents] No Rigidbody found on the basket or its parents.", this);
            enabled = false;
            return;
        }

        // Solid basket colliders (walls, base, handle) — caught objects ignore these
        var solid = new List<Collider>();
        foreach (Collider c in _basketRb.GetComponentsInChildren<Collider>(true))
            if (!c.isTrigger) solid.Add(c);
        _basketColliders = solid.ToArray();
    }

    void OnTriggerStay(Collider other)
    {
        if (!enabled) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || rb == _basketRb) return;
        if ((catchLayers.value & (1 << rb.gameObject.layer)) == 0) return;
        if (_held.ContainsKey(rb) || _grabbedOut.ContainsKey(rb)) return;

        XRGrabInteractable grab = rb.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return; // still in someone's hand

        Vector3 relativeVelocity = GetVelocity(rb) - _basketRb.GetPointVelocity(rb.position);
        if (relativeVelocity.magnitude > captureMaxSpeed) return;

        Capture(rb, grab);
    }

    void Capture(Rigidbody rb, XRGrabInteractable grab)
    {
        var h = new Held
        {
            rb = rb,
            originalParent = rb.transform.parent,
            wasKinematic = rb.isKinematic,
            interpolation = rb.interpolation,
            grab = grab
        };

        if (!rb.isKinematic)
        {
            SetVelocity(rb, Vector3.zero);
            rb.angularVelocity = Vector3.zero;
        }

        rb.isKinematic = true;
        // The parent basket is interpolated; the child follows it visually through the hierarchy.
        rb.interpolation = RigidbodyInterpolation.None;
        rb.transform.SetParent(_basketRb.transform, true); // keep the basket's scale uniform to avoid skewing
        IgnoreBasket(rb, true);

        if (grab != null)
        {
            h.onGrabbed = _ => OnContentGrabbed(h);
            grab.selectEntered.AddListener(h.onGrabbed);
        }

        _held[rb] = h;
    }

    // A hand grabbed a caught object: let it go.
    void OnContentGrabbed(Held h)
    {
        h.grab.selectEntered.RemoveListener(h.onGrabbed);
        _held.Remove(h.rb);

        IgnoreBasket(h.rb, false);
        h.rb.transform.SetParent(h.originalParent, true);

        // XRI cached "kinematic + parented to basket" at the start of the grab and will
        // restore that when the hand lets go. Put the real values back after that happens.
        h.onDropped = _ => OnContentDropped(h);
        h.grab.selectExited.AddListener(h.onDropped);
        _grabbedOut[h.rb] = h;
    }

    void OnContentDropped(Held h)
    {
        if (h.grab != null) h.grab.selectExited.RemoveListener(h.onDropped);
        _grabbedOut.Remove(h.rb);
        if (h.rb == null) return;

        h.rb.transform.SetParent(h.originalParent, true);
        h.rb.isKinematic = h.wasKinematic;
        h.rb.interpolation = h.interpolation;
    }

    // Only used if the zone gets disabled, so nothing is left frozen in place.
    void ReleaseAll()
    {
        _scratch.Clear();
        _scratch.AddRange(_held.Keys);

        foreach (Rigidbody key in _scratch)
        {
            Held h = _held[key];
            _held.Remove(key);
            if (h.grab != null) h.grab.selectEntered.RemoveListener(h.onGrabbed);
            if (h.rb == null) continue;

            IgnoreBasket(h.rb, false);
            h.rb.transform.SetParent(h.originalParent, true);
            h.rb.isKinematic = h.wasKinematic;
            h.rb.interpolation = h.interpolation;
        }
    }

    void OnDisable()
    {
        if (_basketRb != null) ReleaseAll();
    }

    void IgnoreBasket(Rigidbody rb, bool ignore)
    {
        foreach (Collider own in rb.GetComponentsInChildren<Collider>())
        {
            if (own == null || own.isTrigger) continue;
            foreach (Collider basketCol in _basketColliders)
                if (basketCol != null) Physics.IgnoreCollision(own, basketCol, ignore);
        }
    }

    static Vector3 GetVelocity(Rigidbody rb)
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }

    static void SetVelocity(Rigidbody rb, Vector3 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }
}