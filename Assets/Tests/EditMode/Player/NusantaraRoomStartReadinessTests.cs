using System.Collections.Generic;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class NusantaraRoomStartReadinessTests
    {
        private static NusantaraRoomRosterSnapshot CreateLockedRoster()
        {
            var participants = new List<NusantaraRoomParticipant>();
            for (int i = 0; i < NusantaraRoomRosterSnapshot.MaximumPlayers; i++)
            {
                GameTeam team = i < NusantaraRoomRosterSnapshot.PlayersPerTeam
                    ? GameTeam.Garuda
                    : GameTeam.Rajawali;

                participants.Add(new NusantaraRoomParticipant(
                    "account-" + i,
                    "session-player-" + i,
                    "Player " + i,
                    NusantaraParticipantConnectionState.Connected,
                    true,
                    team));
            }

            bool created = NusantaraRoomRosterSnapshot.TryCreate(
                "room-test", 1, true, participants,
                out NusantaraRoomRosterSnapshot snapshot,
                out string error);

            Assert.IsTrue(created, error);
            return snapshot;
        }

        private static List<string> GetMatchingIds()
        {
            var ids = new List<string>();
            for (int i = 0; i < NusantaraRoomRosterSnapshot.MaximumPlayers; i++)
                ids.Add("session-player-" + i);
            return ids;
        }

        [Test]
        public void ExactSessionMembership_IsAccepted()
        {
            Assert.IsTrue(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
                CreateLockedRoster(), GetMatchingIds(), out string error), error);
        }

        [Test]
        public void DifferentParticipant_IsRejectedEvenWhenCountMatches()
        {
            List<string> ids = GetMatchingIds();
            ids[9] = "unrelated-session-player";

            Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
                CreateLockedRoster(), ids, out _));
        }

        [Test]
        public void DuplicateSessionId_IsRejected()
        {
            List<string> ids = GetMatchingIds();
            ids[9] = ids[0];

            Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
                CreateLockedRoster(), ids, out _));
        }

        [Test]
        public void MissingSessionMember_IsRejected()
        {
            List<string> ids = GetMatchingIds();
            ids.RemoveAt(9);

            Assert.IsFalse(NusantaraRoomStartReadiness.TryValidateConnectedParticipants(
                CreateLockedRoster(), ids, out _));
        }
    }
}
