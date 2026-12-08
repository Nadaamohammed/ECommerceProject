using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTimeOffset CraetedAt { get; protected set; }
    public DateTimeOffset? UpdatedAt { get; protected set; }


}
