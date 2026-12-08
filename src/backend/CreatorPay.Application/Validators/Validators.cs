using CreatorPay.Application.DTOs;
using FluentValidation;
using CreatorPay.Domain.Common;

namespace CreatorPay.Application.Validators;

public static class DobRules
{
    public static bool Reasonable(DateOnly? d) =>
        d == null || (d <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18))
                   && d >= new DateOnly(1900, 1, 1));
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.DateOfBirth).Must(DobRules.Reasonable)
            .WithMessage("Ange ett rimligt födelsedatum — du måste vara minst 18 år, som i våra villkor.");
        RuleFor(x => x.SelfieUrl).NotEmpty()
            .When(x => string.Equals(x.Role, "Creator", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Selfie krävs för creators — den används för identitetsverifiering.");
        RuleFor(x => x.SelfieUrl).Must(CreatorPay.Application.Common.MediaValidation.IsValidImageRef)
            .WithMessage("Ogiltig selfie-bild");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128)
            .Matches(@"[A-Z]").WithMessage("Lösenord måste innehålla minst en versal")
            .Matches(@"[a-z]").WithMessage("Lösenord måste innehålla minst en gemen")
            .Matches(@"[0-9]").WithMessage("Lösenord måste innehålla minst en siffra");
        RuleFor(x => x.Role).NotEmpty().Must(r => r == "Brand" || r == "Creator")
            .WithMessage("Role must be Brand or Creator");
        When(x => x.Role == "Brand", () =>
        {
            RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.OrganizationNumber).NotEmpty().MaximumLength(50)
                .Must(OrgNumber.IsValid).WithMessage("Organisationsnumret är inte giltigt — 10 siffror och kontrollsiffran måste stämma");
        });
        When(x => x.Role == "Creator", () =>
        {
            RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(100);
            // TikTok connection is mandatory at sign-up (handle now, OAuth verification after approval).
            RuleFor(x => x.TikTokUsername).NotEmpty()
                .WithMessage("TikTok-användarnamn krävs vid registrering")
                .MaximumLength(100);
            RuleFor(x => x.InstagramUsername).MaximumLength(100);
        });
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128)
            .Matches(@"[A-Z]").WithMessage("Lösenord måste innehålla minst en versal")
            .Matches(@"[a-z]").WithMessage("Lösenord måste innehålla minst en gemen")
            .Matches(@"[0-9]").WithMessage("Lösenord måste innehålla minst en siffra");
    }
}

public class ChangeEmailRequestValidator : AbstractValidator<ChangeEmailRequest>
{
    public ChangeEmailRequestValidator()
    {
        RuleFor(x => x.NewEmail).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.CurrentPassword).NotEmpty();
    }
}

public class VerifyEmailRequestValidator : AbstractValidator<VerifyEmailRequest>
{
    public VerifyEmailRequestValidator() => RuleFor(x => x.Token).NotEmpty().MaximumLength(300);
}

public class UpsertTapRequestValidator : AbstractValidator<UpsertTapRequest>
{
    public UpsertTapRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MonthlyBudget).GreaterThanOrEqualTo(500)
            .WithMessage("Månadsbudgeten måste vara minst 500 kr");
        RuleFor(x => x.Cpm).GreaterThanOrEqualTo(PayoutRuleValidator.MinCpmSek)
            .WithMessage($"CPM måste vara minst {PayoutRuleValidator.MinCpmSek:0} kr per 1 000 views");
        RuleFor(x => x.PayoutCapPerVideo).GreaterThan(0).When(x => x.PayoutCapPerVideo.HasValue);
        RuleFor(x => x.MonthlyCapPerCreator).GreaterThan(0).When(x => x.MonthlyCapPerCreator.HasValue);
        RuleFor(x => x.Brief).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.ContentInstructions).MaximumLength(4000);
        RuleFor(x => x.RequiredHashtag).NotEmpty().MaximumLength(60)
            .Matches(@"^#?[A-Za-z0-9_åäöÅÄÖ]+$").WithMessage("Hashtag får bara innehålla bokstäver, siffror och _");
    }
}

public class CreateBrandPostRequestValidator : AbstractValidator<CreateBrandPostRequest>
{
    public CreateBrandPostRequestValidator()
    {
        RuleFor(x => x.Body).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.ImageUrl).Must(CreatorPay.Application.Common.MediaValidation.IsValidImageRef)
            .WithMessage("Ogiltig bild");
    }
}

public class CheckEmailRequestValidator : AbstractValidator<CheckEmailRequest>
{
    public CheckEmailRequestValidator() => RuleFor(x => x.Email).NotEmpty().EmailAddress();
}

public class CheckTikTokRequestValidator : AbstractValidator<CheckTikTokRequest>
{
    public CheckTikTokRequestValidator() => RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
}

public class ResendVerificationRequestValidator : AbstractValidator<ResendVerificationRequest>
{
    public ResendVerificationRequestValidator() => RuleFor(x => x.Email).NotEmpty().EmailAddress();
}

public class BroadcastRequestValidator : AbstractValidator<BroadcastRequest>
{
    public BroadcastRequestValidator()
    {
        RuleFor(x => x.Audience).Must(a => a is "All" or "Creators" or "Brands")
            .WithMessage("Målgrupp måste vara All, Creators eller Brands");
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
    }
}

public class CreateAdminRequestValidator : AbstractValidator<CreateAdminRequest>
{
    public CreateAdminRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(12).MaximumLength(128)
            .Matches(@"[A-Z]").WithMessage("Lösenord måste innehålla minst en versal")
            .Matches(@"[a-z]").WithMessage("Lösenord måste innehålla minst en gemen")
            .Matches(@"[0-9]").WithMessage("Lösenord måste innehålla minst en siffra");
    }
}

public class ForgotPasswordRequestValidator : AbstractValidator<ForgotPasswordRequest>
{
    public ForgotPasswordRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128)
            .Matches(@"[A-Z]").WithMessage("Lösenord måste innehålla minst en versal")
            .Matches(@"[a-z]").WithMessage("Lösenord måste innehålla minst en gemen")
            .Matches(@"[0-9]").WithMessage("Lösenord måste innehålla minst en siffra");
    }
}

public class CreateCampaignRequestValidator : AbstractValidator<CreateCampaignRequest>
{
    private static readonly string[] ValidPayoutModels = ["Fixed", "Tiered", "CPM", "Hybrid"];

    public CreateCampaignRequestValidator()
    {
        // These messages are shown to the brand as-is, so they are written for a
        // person: what is wrong and what to do about it.
        RuleFor(x => x.Name).NotEmpty().WithMessage("Ge kampanjen ett namn.")
            .MaximumLength(200).WithMessage("Namnet får vara högst 200 tecken.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Skriv en beskrivning som creators kan läsa.")
            .MaximumLength(5000).WithMessage("Beskrivningen får vara högst 5 000 tecken.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("Välj en kategori.").MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().WithMessage("Välj ett land.").MaximumLength(2);
        RuleFor(x => x.RequiredHashtag).NotEmpty().WithMessage("Ange en hashtag som creators ska använda.")
            .MaximumLength(100).WithMessage("Hashtaggen får vara högst 100 tecken.");
        RuleFor(x => x.PayoutModel).NotEmpty().WithMessage("Välj en ersättningsmodell.")
            .Must(m => ValidPayoutModels.Contains(m)).WithMessage("Ersättningsmodellen känns inte igen.");
        RuleFor(x => x.Budget).GreaterThan(0).WithMessage("Ange en budget större än 0 kr.");
        RuleFor(x => x.MaxCreators).GreaterThan(0).WithMessage("Kampanjen behöver plats för minst 1 creator.")
            .LessThanOrEqualTo(1000).WithMessage("Högst 1 000 creators per kampanj.");
        RuleFor(x => x.StartDate).GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Startdatumet kan inte vara bakåt i tiden. Välj idag eller senare.");
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate)
            .WithMessage("Slutdatumet måste vara efter startdatumet.");
        RuleFor(x => x.MinViews).GreaterThanOrEqualTo(0).WithMessage("Minsta antal views kan inte vara negativt.");

        RuleForEach(x => x.PayoutRules).SetValidator(new PayoutRuleValidator());
        RuleFor(x => x.PayoutRules).Must(r => r != null && r.Count > 0)
            .WithMessage("Lägg till minst en utbetalningsregel.");
    }
}

public class PayoutRuleValidator : AbstractValidator<PayoutRuleDto>
{
    /// <summary>Locked business rule: CPM compensation may never be below 20 SEK per 1000 views.</summary>
    public const decimal MinCpmSek = 20m;

    public PayoutRuleValidator()
    {
        RuleFor(x => x.PayoutType).NotEmpty().WithMessage("Välj en utbetalningstyp.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Utbetalningsbeloppet måste vara större än 0 kr.");
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(MinCpmSek)
            .When(x => string.Equals(x.PayoutType, "CPM", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Priset måste vara minst 20 kr per 1 000 visningar");
        RuleFor(x => x.MinViews).GreaterThanOrEqualTo(0).WithMessage("Antalet views kan inte vara negativt.");
        RuleFor(x => x.MaxViews).GreaterThan(x => x.MinViews)
            .When(x => x.MaxViews.HasValue)
            .WithMessage("Trappstegets övre gräns måste vara högre än den undre.");
    }
}

public class ApplyToCampaignRequestValidator : AbstractValidator<ApplyToCampaignRequest>
{
    public ApplyToCampaignRequestValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Message).MaximumLength(2000);
    }
}

public class SubmitVideoRequestValidator : AbstractValidator<SubmitVideoRequest>
{
    public SubmitVideoRequestValidator()
    {
        RuleFor(x => x.VideoUrl).NotEmpty().MaximumLength(500)
            .Must(IsValidTikTokUrl)
            .WithMessage("Must be a valid TikTok URL (https://www.tiktok.com/@user/video/...)");
    }

    private static bool IsValidTikTokUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return false;
        if (uri.Scheme != "https")
            return false;
        return uri.Host is "www.tiktok.com" or "tiktok.com" or "vm.tiktok.com";
    }
}

public class RequestPayoutRequestValidator : AbstractValidator<RequestPayoutRequest>
{
    public RequestPayoutRequestValidator()
    {
        RuleFor(x => x.CalculationId).NotEmpty();
    }
}
