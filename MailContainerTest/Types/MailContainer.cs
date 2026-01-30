namespace MailContainerTest.Types
{
    public class MailContainer
    {
        public string MailContainerNumber { get; set; } 
        public int Capacity { get; set; }   
        public MailContainerStatus Status { get; set; }
        public AllowedMailType AllowedMailType { get; set; }

        // If the container is not operational then it is not in a valid state
        public bool IsInValidState() {
            return Status == MailContainerStatus.Operational;
        }

    }
}
