using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerMatchHistoryTests
    {
        private static PlayerMatchHistoryEntry CreateValidEntry()
        {
            return new PlayerMatchHistoryEntry
            {
                matchId = "match_001",
                modeId = "team_deathmatch",
                mapId = "aceh_coast",
                seasonId = "season_01",
                playedAtUtc = "2026-12-27T00:00:00Z",
                result = MatchResult.Win,
                eliminations = 8,
                deaths = 2,
                assists = 3,
                score = 1250,
                durationSeconds = 600
            };
        }

        [Test]
        public void ValidServerEntry_PassesValidation()
        {
            Assert.IsTrue(CreateValidEntry().TryValidate(out var error));
            Assert.IsNull(error);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("bad id")]
        [TestCase("this_identifier_is_far_too_long_to_be_accepted_by_the_match_history_contract")]
        public void InvalidIdentifiers_AreRejected(string id)
        {
            var entry = CreateValidEntry();
            entry.matchId = id;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("match_history_id_invalid", error);
        }

        [TestCase("not-a-date")]
        [TestCase("2026-12-27T07:00:00+07:00")]
        public void InvalidOrNonUtcTimestamp_IsRejected(string timestamp)
        {
            var entry = CreateValidEntry();
            entry.playedAtUtc = timestamp;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("match_history_timestamp_invalid", error);
        }

        [Test]
        public void NegativeStatistics_AreRejected()
        {
            var entry = CreateValidEntry();
            entry.assists = -1;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("match_history_statistics_invalid", error);
        }

        [TestCase(0)]
        [TestCase(7201)]
        public void OutOfRangeDuration_IsRejected(int duration)
        {
            var entry = CreateValidEntry();
            entry.durationSeconds = duration;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("match_history_duration_invalid", error);
        }

        [Test]
        public void UndefinedResult_IsRejected()
        {
            var entry = CreateValidEntry();
            entry.result = (MatchResult)99;

            Assert.IsFalse(entry.TryValidate(out var error));
            Assert.AreEqual("match_history_result_invalid", error);
        }
    }
}
