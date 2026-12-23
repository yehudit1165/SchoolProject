namespace Dal;

using System.Xml.Linq;

internal static class Config
{
    private static readonly string s_dataConfigFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/data-config.xml"));

    private static int GetNextId(string elementName)
    {
        XElement config = XElement.Load(s_dataConfigFileName);

        XElement element = config.Element(elementName)
            ?? throw new DalConfigException($"Element {elementName} not found in data-config.xml");

        int currentId = int.Parse(element.Value);

        element.Value = (currentId + 1).ToString();

        config.Save(s_dataConfigFileName);

        return currentId;
    }

    internal static int NextAnswerId => GetNextId(nameof(NextAnswerId));

    internal static int NextExamId => GetNextId(nameof(NextExamId));

    internal static int NextQuestionId => GetNextId(nameof(NextQuestionId));

    internal static int NextStudentQuestionId => GetNextId(nameof(NextStudentQuestionId));

    internal static int NextStudentExamId => GetNextId(nameof(NextStudentExamId));
}