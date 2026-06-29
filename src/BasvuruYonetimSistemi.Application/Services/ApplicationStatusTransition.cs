using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Application.Services;

public static class ApplicationStatusTransition
{
    private static readonly Dictionary<ApplicationStatus, HashSet<ApplicationStatus>> AllowedTransitions = new()
    {
        [ApplicationStatus.Pending] = [ApplicationStatus.UnderReview],
        [ApplicationStatus.UnderReview] = [ApplicationStatus.Approved, ApplicationStatus.Rejected],
        [ApplicationStatus.Approved] = [],
        [ApplicationStatus.Rejected] = []
    };

    public static bool CanTransition(ApplicationStatus current, ApplicationStatus target) =>
        AllowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(target);

    public static string GetTransitionErrorMessage(ApplicationStatus current, ApplicationStatus target) =>
        $"'{current}' durumundan '{target}' durumuna geçiş yapılamaz.";
}
