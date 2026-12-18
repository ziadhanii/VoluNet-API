using Core.DTOs.Chatbot;
using FluentValidation;

namespace API.Validators;

public class MessageRequestValidator : AbstractValidator<MessageRequest>
{
    public MessageRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message cannot be empty.");
    }
}
