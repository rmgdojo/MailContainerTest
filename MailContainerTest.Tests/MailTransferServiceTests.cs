using MailContainerTest.Services;
using MailContainerTest.Types;
using MailContainerTest.Data;
using Xunit;
using Moq;

namespace MailContainerTest.Tests
{
    public class MailTransferServiceTests
    {
        // Testing 3 scenarios:
        // When a transfer is valid
        // When a transfer is invalid
        // When a container is null

        [Fact]
        public void MakeMailTransfer_TransferIsValid_ReturnsSuccess()
        {
            var mockDataStore = new Mock<IMailContainerDataStore>();

            var sourceContainer = new MailContainer()
            {
                MailContainerNumber = "Source",
                Capacity = 100,
                Status = MailContainerStatus.Operational,
                AllowedMailType = AllowedMailType.StandardLetter
            };

            var destContainer = new MailContainer()
            {
                MailContainerNumber = "Destination",
                Capacity = 10,
                Status = MailContainerStatus.Operational,
                AllowedMailType = AllowedMailType.StandardLetter
            };

            var request = new MakeMailTransferRequest()
            {
                SourceMailContainerNumber = "Source",
                DestinationMailContainerNumber = "Destination",
                NumberOfMailItems = 8,
                MailType = MailType.StandardLetter
            };

            mockDataStore.Setup(x => x.GetMailContainer("Source")).Returns(sourceContainer);
            mockDataStore.Setup(x => x.GetMailContainer("Destination")).Returns(destContainer);

            var transferService = new MailTransferService(mockDataStore.Object);

            var result = transferService.MakeMailTransfer(request);

            Assert.True(result.Success);
            Assert.Equal(92, sourceContainer.Capacity);
            Assert.Equal(18, destContainer.Capacity);
        }
    }
}
