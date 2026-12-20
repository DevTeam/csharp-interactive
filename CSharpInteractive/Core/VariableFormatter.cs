namespace CSharpInteractive.Core;

using System.Text;
using Microsoft.CodeAnalysis.Scripting;

internal static class VariableFormatter
{
    public static string Format(ScriptVariable variable)
    {
        try
        {
            var sb = new StringBuilder();
            if (variable.IsReadOnly)
            {
                sb.Append("readonly ");
            }

            sb.Append(variable.Type.Name);
            sb.Append(' ');
            sb.Append(variable.Name);
            sb.Append(" = ");
            sb.Append(variable.Value);
            return sb.ToString();
        }
        catch
        {
            return variable.ToString() ?? "null";
        }
    }
}
