using Fluent.Infrastructure.FluentAttribute;
using Fluent.Infrastructure.FluentModel;
using System;

namespace UncleAuto.Models
{
    [FluentMapTo(typeof(ForumForm))]
    public class Forum : BaseEntityClass
    {
        public string Description { get; set; }
        public DateTime UpdateDate { get; set; }
    }

    public class ForumForm : BaseEntityClass
    {
        public string Name { get; set; }
    }
}