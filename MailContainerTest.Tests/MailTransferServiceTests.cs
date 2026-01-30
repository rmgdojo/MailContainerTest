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
        // When a transfer is invalid in 2 scenarios - (Request or container has different mail type)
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

            mockDataStore.Verify(x => x.UpdateMailContainer(sourceContainer), Times.Once);
            mockDataStore.Verify(x => x.UpdateMailContainer(destContainer), Times.Once);
        }

        [Fact]
        public void MakeMailTransfer_RequestMailTypeIsInValid_ReturnsFailure()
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
                MailType = MailType.LargeLetter
            };

            mockDataStore.Setup(x => x.GetMailContainer("Source")).Returns(sourceContainer);
            mockDataStore.Setup(x => x.GetMailContainer("Destination")).Returns(destContainer);

            var transferService = new MailTransferService(mockDataStore.Object);

            var result = transferService.MakeMailTransfer(request);

            Assert.False(result.Success);
            Assert.Equal(100, sourceContainer.Capacity);
            Assert.Equal(10, destContainer.Capacity);

            mockDataStore.Verify(x => x.UpdateMailContainer(It.IsAny<MailContainer>()), Times.Never);
        }

        [Fact]
        public void MakeMailTransfer_ContainerMailTypeIsInValid_ReturnsFailure()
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
                AllowedMailType = AllowedMailType.LargeLetter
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

            Assert.False(result.Success);
            Assert.Equal(100, sourceContainer.Capacity);
            Assert.Equal(10, destContainer.Capacity);

            mockDataStore.Verify(x => x.UpdateMailContainer(It.IsAny<MailContainer>()), Times.Never);
        }

        [Fact]
        public void MakeMailTransfer_ContainerDoesNotExist_ReturnsFailure()
        {
            var mockDataStore = new Mock<IMailContainerDataStore>();

            var destContainer = new MailContainer()
            {
                MailContainerNumber = "Destination",
                Capacity = 10,
                Status = MailContainerStatus.Operational,
                AllowedMailType = AllowedMailType.LargeLetter
            };

            var request = new MakeMailTransferRequest()
            {
                SourceMailContainerNumber = "Source",
                DestinationMailContainerNumber = "Destination",
                NumberOfMailItems = 8,
                MailType = MailType.StandardLetter
            };

            mockDataStore.Setup(x => x.GetMailContainer("Source")).Returns((MailContainer)null);
            mockDataStore.Setup(x => x.GetMailContainer("Destination")).Returns(destContainer);

            var transferService = new MailTransferService(mockDataStore.Object);

            var result = transferService.MakeMailTransfer(request);

            Assert.False(result.Success);
            Assert.Equal(10, destContainer.Capacity);

            mockDataStore.Verify(x => x.UpdateMailContainer(It.IsAny<MailContainer>()), Times.Never);
        }
    }
}
