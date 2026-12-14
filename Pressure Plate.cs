using UnityEngine;
using System.Collections.Generic;

public class PressurePlate : MonoBehaviour
{
    [Header("Colour Requirement")]
    public PuzzleColour requiredColour;

    [Header("Visual Settings")]
    public Renderer plateRenderer;

    public Color inactiveColor = Color.blue;
    public Color activeColor = Color.green;

    [Header("Activation Status")]
    public bool isActivated;

    private HashSet<Collider> correctBlocks =
        new HashSet<Collider>();

    private void Start()
    {
        isActivated = false;
        plateRenderer.material.color = inactiveColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;

        if (body == null)
            return;

        BlockColour block = body.GetComponent<BlockColour>();

        if (block != null &&
            block.blockColour == requiredColour)
        {
            correctBlocks.Add(other);
            ActivatePlate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (correctBlocks.Remove(other) &&
            correctBlocks.Count == 0)
        {
            DeactivatePlate();
        }
    }

    private void ActivatePlate()
    {
        if (isActivated)
            return;

        isActivated = true;
        plateRenderer.material.color = activeColor;

        Debug.Log(requiredColour +
            " Pressure Plate Activated!");
    }

    private void DeactivatePlate()
    {
        isActivated = false;
        plateRenderer.material.color = inactiveColor;

        Debug.Log(requiredColour +
            " Pressure Plate Deactivated!");
    }
}

