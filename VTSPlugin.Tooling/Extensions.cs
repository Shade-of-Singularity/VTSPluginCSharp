using System.CodeDom.Compiler;

namespace VTSPlugin.Tooling;

public static class Extensions
{
    public static void ScopeLine(this IndentedTextWriter w)
    {
        w.WriteLine('{'); w.Indent++;
    }
    public static void UnScopeLine(this IndentedTextWriter w)
    {
        w.Indent--; w.WriteLine('}');
    }
}
