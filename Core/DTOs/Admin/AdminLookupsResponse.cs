namespace Core.DTOs.Admin;

public record AdminLookupValue(int Value, string Name);

public record AdminLookupsResponse(
    IReadOnlyList<AdminLookupValue> Categories,
    IReadOnlyList<AdminLookupValue> Governorates,
    IReadOnlyList<AdminLookupValue> Genders,
    IReadOnlyList<AdminLookupValue> Education,
    IReadOnlyList<AdminLookupValue> Interests,
    IReadOnlyList<AdminLookupValue> Skills);
