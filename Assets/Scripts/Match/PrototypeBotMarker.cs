using UnityEngine;

/// <summary>
/// Explicit ownership marker for locally spawned greybox practice bots.
/// This marker is not a network identity and must never be used as proof
/// that a participant is an AI in an authoritative online match.
/// </summary>
[DisallowMultipleComponent]
public sealed class PrototypeBotMarker : MonoBehaviour
{
}
