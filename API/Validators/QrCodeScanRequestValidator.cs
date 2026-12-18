using Core.DTOs.Attendance;
using FluentValidation;

namespace API.Validators;

public class QrCodeScanRequestValidator : AbstractValidator<QrCodeScanRequest>
{
    public QrCodeScanRequestValidator()
    {
        RuleFor(x => x.QRCodeData)
            .NotEmpty().WithMessage("QR code data is required.");
    }
}
