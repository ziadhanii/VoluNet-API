namespace Core.Common;

public sealed record EgyptianNationalIdData(DateOnly BirthDate, GenderType Gender, Governorate? Governorate, bool IsForeignResident);

public static class EgyptianNationalId
{
    private const int ExpectedLength = 14;

    private static readonly int[] Weights = { 2, 7, 6, 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };

    private static readonly IReadOnlyDictionary<int, Governorate> GovernorateByCode = new Dictionary<int, Governorate>
    {
        [1] = Governorate.Cairo,
        [2] = Governorate.Alexandria,
        [3] = Governorate.PortSaid,
        [4] = Governorate.Suez,
        [11] = Governorate.Damietta,
        [12] = Governorate.Dakahlia,
        [13] = Governorate.Sharqia,
        [14] = Governorate.Qaliubiya,
        [15] = Governorate.KafrElSheikh,
        [16] = Governorate.Gharbia,
        [17] = Governorate.Menoufia,
        [18] = Governorate.Beheira,
        [19] = Governorate.Ismailia,
        [21] = Governorate.Giza,
        [22] = Governorate.BeniSuef,
        [23] = Governorate.Fayoum,
        [24] = Governorate.Minya,
        [25] = Governorate.Assiut,
        [26] = Governorate.Sohag,
        [27] = Governorate.Qena,
        [28] = Governorate.Aswan,
        [29] = Governorate.Luxor,
        [31] = Governorate.RedSea,
        [32] = Governorate.NewValley,
        [33] = Governorate.Matrouh,
        [34] = Governorate.NorthSinai,
        [35] = Governorate.SouthSinai
    };

    private const int ForeignResidentCode = 88;

    public static bool TryParse(string? value, out EgyptianNationalIdData? data)
    {
        data = null;

        if (value is null)
            return false;

        var digits = value.Trim();
        if (digits.Length != ExpectedLength || !digits.All(char.IsAsciiDigit))
            return false;

        var century = digits[0] - '0';
        var yearOfCentury = Number(digits, 1, 2);
        var year = century switch
        {
            2 => 1900 + yearOfCentury,
            3 => 2000 + yearOfCentury,
            _ => -1
        };

        if (year < 0)
            return false;

        var month = Number(digits, 3, 2);
        var day = Number(digits, 5, 2);

        if (month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            return false;

        var birthDate = new DateOnly(year, month, day);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (birthDate > today || birthDate < today.AddYears(-120))
            return false;

        var governorateCode = Number(digits, 7, 2);
        Governorate? governorate = null;
        var isForeignResident = governorateCode == ForeignResidentCode;

        if (!isForeignResident)
        {
            if (!GovernorateByCode.TryGetValue(governorateCode, out var mapped))
                return false;

            governorate = mapped;
        }

        var gender = (digits[12] - '0') % 2 == 1 ? GenderType.Male : GenderType.Female;

        var sum = 0;
        for (var i = 0; i < Weights.Length; i++)
            sum += (digits[i] - '0') * Weights[i];

        var checkDigit = (11 - sum % 11) % 11;
        if (checkDigit >= 10 || checkDigit != digits[13] - '0')
            return false;

        data = new EgyptianNationalIdData(birthDate, gender, governorate, isForeignResident);
        return true;
    }

    private static int Number(string digits, int start, int length)
        => int.Parse(digits.AsSpan(start, length));
}
