using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Backend boundary for resolving verified Unity Authentication Player IDs to
/// stable Nusantara Account IDs. Implementations must authenticate to the
/// backend securely and must never trust a client-supplied account mapping.
/// No production implementation is provided by this contract.
/// </summary>
public interface INusantaraAccountIdentityResolver
{
    Task<IReadOnlyDictionary<string, string>> ResolveAccountIdsAsync(
        IReadOnlyList<string> unityPlayerIds,
        CancellationToken cancellationToken);
}

/// <summary>
/// Converts a backend-resolved mapping and the current Unity session membership
/// snapshot into the existing identity-binding input. This validates exact
/// consistency only; it cannot prove that the mapping came from a trusted backend.
/// </summary>
public static class NusantaraTrustedAccountIdentityResolution
{
    public static bool TryCreateSessionMembers(
        IReadOnlyList<string> currentUnityPlayerIds,
        IReadOnlyDictionary<string, string> trustedAccountIdsByUnityPlayerId,
        out IReadOnlyList<NusantaraSessionMemberIdentity> members,
        out string error)
    {
        members = new ReadOnlyCollection<NusantaraSessionMemberIdentity>(
            new List<NusantaraSessionMemberIdentity>());
        error = string.Empty;

        if (currentUnityPlayerIds == null || currentUnityPlayerIds.Count == 0)
        {
            error = "Snapshot Unity session player belum tersedia.";
            return false;
        }

        if (trustedAccountIdsByUnityPlayerId == null ||
            trustedAccountIdsByUnityPlayerId.Count != currentUnityPlayerIds.Count)
        {
            error = "Mapping akun tepercaya harus cocok persis dengan anggota session.";
            return false;
        }

        var playerIds = new HashSet<string>(StringComparer.Ordinal);
        var accountIds = new HashSet<string>(StringComparer.Ordinal);
        var resolved = new List<NusantaraSessionMemberIdentity>(currentUnityPlayerIds.Count);

        foreach (string unityPlayerId in currentUnityPlayerIds)
        {
            if (string.IsNullOrWhiteSpace(unityPlayerId) ||
                !string.Equals(unityPlayerId, unityPlayerId.Trim(), StringComparison.Ordinal) ||
                !playerIds.Add(unityPlayerId))
            {
                error = "Snapshot session berisi Unity Player ID kosong, tidak kanonis, atau duplikat.";
                return false;
            }

            if (!trustedAccountIdsByUnityPlayerId.TryGetValue(
                    unityPlayerId, out string accountId) ||
                string.IsNullOrWhiteSpace(accountId) ||
                !string.Equals(accountId, accountId.Trim(), StringComparison.Ordinal) ||
                !accountIds.Add(accountId))
            {
                error = "Mapping akun hilang, tidak kanonis, kosong, atau menghubungkan lebih dari satu pemain ke akun yang sama.";
                return false;
            }

            resolved.Add(new NusantaraSessionMemberIdentity(accountId, unityPlayerId));
        }

        foreach (string mappedUnityPlayerId in trustedAccountIdsByUnityPlayerId.Keys)
        {
            if (string.IsNullOrWhiteSpace(mappedUnityPlayerId) ||
                !playerIds.Contains(mappedUnityPlayerId))
            {
                error = "Mapping backend memuat Unity Player ID tambahan yang tidak ada di session.";
                return false;
            }
        }

        members = new ReadOnlyCollection<NusantaraSessionMemberIdentity>(resolved);
        return true;
    }
}
