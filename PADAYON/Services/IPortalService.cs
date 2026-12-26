using PADAYON.Models;

namespace PADAYON.Services;

public interface IPortalService
{
    Task<ProfileResponse?> GetProfileAsync(string userId, CancellationToken cancellationToken);
    Task<StudentDashboardResponse?> GetDashboardAsync(string studentId, CancellationToken cancellationToken);
    Task<EnrollmentPageResponse?> GetEnrollmentAsync(string studentId, CancellationToken cancellationToken);
    Task<SubjectsPageResponse?> GetSubjectsAsync(string studentId, CancellationToken cancellationToken);
    Task<bool> SetEnrollmentAsync(string studentId, EnrollmentToggleRequest request, CancellationToken cancellationToken);
    Task<bool> ConfirmEnrollmentAsync(string studentId, CancellationToken cancellationToken);
    Task<TermResponse> GetTermAsync(CancellationToken cancellationToken);
    Task<TermResponse> UpdateTermAsync(TermUpdateRequest request, CancellationToken cancellationToken);
    Task<TermResponse> SetEnrollmentOpenAsync(bool isOpen, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProfileResponse>> SearchStudentsAsync(string query, CancellationToken cancellationToken);
    Task<StudentRecordResponse?> GetStudentRecordAsync(string studentId, CancellationToken cancellationToken);
    Task<bool> UpdateStudentAsync(string studentId, StudentProfileUpdateRequest request, CancellationToken cancellationToken);
    Task<bool> SetStudentCourseTagAsync(string studentId, string courseCode, CourseTagRequest request, CancellationToken cancellationToken);
    Task<bool> SetStaffEnrollmentAsync(string studentId, string courseCode, bool enroll, CancellationToken cancellationToken);
    Task<bool> UpdateStaffProfileAsync(string userId, StaffProfileUpdateRequest request, CancellationToken cancellationToken);
}
