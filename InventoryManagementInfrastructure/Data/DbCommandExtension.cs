using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace InventoryManagementInfrastructure.Data
{
    public static class DbCommandExtension
    {
        public static void AddParameter(
           this IDbCommand command,
           string name,
           object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
