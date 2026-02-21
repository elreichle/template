using template.domain.Common;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace template.persist.repo.Common;

public abstract class EntityIdTypeHandler<TId> : SqlMapper.TypeHandler<TId>
    where TId : EntityId
{
    public override void SetValue(IDbDataParameter parameter, TId? value)
    {
        parameter.Value = value?.Value ?? (object)DBNull.Value;
    }

    public override TId Parse(object value)
    {
        var guid = (Guid)value;
        return (TId)Activator.CreateInstance(typeof(TId), guid)!;
    }
}