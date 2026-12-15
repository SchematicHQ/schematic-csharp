namespace SchematicHQ.Client.Datastream
{
    internal static class CompanyParent
    {
        internal const string Field = "parent_id";

        internal static string? GetParentId(this RulesengineCompany company) =>
          string.IsNullOrEmpty(company.ParentId) ? null : company.ParentId;

        internal static void SetParentId(this RulesengineCompany company, string? parentId) =>
          company.ParentId = string.IsNullOrEmpty(parentId) ? null : parentId;
    }
}
