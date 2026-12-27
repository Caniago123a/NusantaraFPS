using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Client intent to transfer diamonds. The sender is always resolved from
    /// the authenticated server session; it is deliberately not a request field.
    /// The selected bucket records provenance, not transfer eligibility.
    /// </summary>
    [Serializable]
    public sealed class NusantaraDiamondTransferRequest
    {
        public string requestId;
        public string recipientPlayerId;
        public NusantaraDiamondBucket bucket;
        public long amount;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!IsIdentifier(requestId) || !IsIdentifier(recipientPlayerId) ||
                !Enum.IsDefined(typeof(NusantaraDiamondBucket), bucket) || amount <= 0)
            {
                errorCode = "diamond_transfer_request_invalid";
                return false;
            }

            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 80)
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
                      (c >= '0' && c <= '9') || c == '_' || c == '-'))
                    return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Shape validation for a trusted transfer-service response only.
    /// It does not authenticate the service or perform a transfer.
    /// </summary>
    [Serializable]
    public sealed class NusantaraDiamondTransferResult
    {
        public bool accepted;
        public string transactionId;
        public string errorCode;
        public NusantaraDiamondWalletSnapshot updatedSenderWallet;

        public bool TryValidate(out string validationErrorCode)
        {
            validationErrorCode = null;

            if (accepted)
            {
                if (!IsIdentifier(transactionId) ||
                    !string.IsNullOrWhiteSpace(errorCode) ||
                    updatedSenderWallet == null ||
                    !updatedSenderWallet.TryValidate(out _))
                {
                    validationErrorCode = "diamond_transfer_success_payload_invalid";
                    return false;
                }

                return true;
            }

            if (string.IsNullOrWhiteSpace(errorCode) || errorCode.Length > 100 ||
                !string.IsNullOrWhiteSpace(transactionId))
            {
                validationErrorCode = "diamond_transfer_rejection_payload_invalid";
                return false;
            }

            if (updatedSenderWallet != null &&
                !updatedSenderWallet.TryValidate(out _))
            {
                validationErrorCode = "diamond_transfer_rejection_wallet_invalid";
                return false;
            }

            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
                      (c >= '0' && c <= '9') || c == '_' || c == '-'))
                    return false;
            }

            return true;
        }
    }
}
