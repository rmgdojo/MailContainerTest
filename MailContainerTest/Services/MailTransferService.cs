using MailContainerTest.Data;
using MailContainerTest.Types;
using System.Configuration;

namespace MailContainerTest.Services
{
    public class MailTransferService : IMailTransferService
    {
        private readonly IMailContainerDataStore _datastore;

        public MailTransferService(IMailContainerDataStore dataStore) {
            _datastore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        }

        /// <summary>
        /// Makes the mail transfer from the request
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MakeMailTransferResult MakeMailTransfer(MakeMailTransferRequest request)
        {
            MailContainer sourceContainer = _datastore.GetMailContainer(request.SourceMailContainerNumber);
            MailContainer destContainer = _datastore.GetMailContainer(request.DestinationMailContainerNumber);

            // Return false early if one container does not exist
            if (sourceContainer is null || destContainer is null)
                return new MakeMailTransferResult { Success = false };

            // Return false early if the containers do not follow the rules
            if (!AreContainersValid(sourceContainer, destContainer, request))
                return new MakeMailTransferResult { Success = false };

            // Capacity is assumed to be unlimited but would be good to handle cases where it goes negative
            sourceContainer.Capacity -= request.NumberOfMailItems; 
            destContainer.Capacity += request.NumberOfMailItems;

            // Update the DB with the current states of the containers
            _datastore.UpdateMailContainer(sourceContainer);
            _datastore.UpdateMailContainer(destContainer);

            return new MakeMailTransferResult { Success = true };
        }

        /// <summary>
        /// Checks if the both containers comply with the request
        /// </summary>
        /// <param name="sourceContainer"></param>
        /// <param name="destContainer"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private bool AreContainersValid(MailContainer sourceContainer, MailContainer destContainer, MakeMailTransferRequest request)
        {
            // Return early if the containers are not in a valid state
            if (!sourceContainer.IsInValidState() || !destContainer.IsInValidState())
                return false;

            // Compare the enums by mapping it
            AllowedMailType mailtype = (request.MailType) switch
            {
                MailType.SmallParcel => AllowedMailType.SmallParcel,
                MailType.StandardLetter => AllowedMailType.StandardLetter,
                MailType.LargeLetter => AllowedMailType.LargeLetter,
                _ => throw new InvalidOperationException("Mail type does not exist")
            };

            // Assumption is if the source does not have the type then it cant be transferred to the destination container
            return sourceContainer.AllowedMailType.HasFlag(mailtype) && destContainer.AllowedMailType.HasFlag(mailtype);
        }
    }
}
