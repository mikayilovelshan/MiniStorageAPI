using Core.Abtract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities.Common
{
    public class BaseEntity : IEntity
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
