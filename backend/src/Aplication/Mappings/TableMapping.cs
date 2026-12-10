using Application.Models.Responses;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings
{
    public static class TableMapping
    {
        public static TableResponse ToResponse(this Table table)
        {
            return new TableResponse(table.Id, table.Number, table.Status);
        }

        public static IEnumerable<TableResponse> ToResponse(this IEnumerable<Table> tables)
        {
            foreach (var table in tables)
            {
                yield return table.ToResponse();
            }
        }
    }
}
