using HelpDesk.API.Domain.Enums;

namespace HelpDesk.API.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; private set; }
        public TicketPriority Priority { get; private set; }
        public string Description { get; private set; } = null!;
        public Guid CreatorId { get; private set; }
        public Guid? AgentId { get; private set; }

        //EF Core
        private Ticket() { }

        public Ticket(TicketPriority priority, string description, Guid creatorId)
        {
            Priority = Priority;
            Description = Description ?? throw new NullReferenceException("Description can`t be null");
            CreatorId = creatorId == Guid.Empty ? throw new NullReferenceException("Creator id can`t be null") : creatorId;
        }
        public void AssignAgent(Guid agentId)
        {
            if(agentId == Guid.Empty)
            {
                throw new ArgumentNullException("Agent id can`t be null",nameof(agentId));
            }
            if(AgentId == agentId)
            {
                throw new ArgumentException("Can`t assign the same Agent", nameof(agentId));
            }
            AgentId = agentId;
        }
        public void ChangePriority(TicketPriority priority)
        {
            if (Priority == priority)
            {
                throw new ArgumentException("You choose the same priority");
            }
            Priority = priority;
        }
       
    }
}
