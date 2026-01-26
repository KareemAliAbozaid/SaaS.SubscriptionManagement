using SaaS.Domain.Base;

namespace SaaS.Domain.Entities
{
    public class Organization : BaseEntity
    {
        public string Name { get; private set; }
        public bool IsActive { get; private set; }


        private Organization() { }


        public Organization(string name)
        {
            Name = name;
            IsActive = true;
        }
    }
}
