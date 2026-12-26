using System.ComponentModel.DataAnnotations;
using PADAYON.Models;
using PADAYON.Services;

namespace PADAYON.Tests;

public class LoginViewModelTests
{
    [Test]
    public void LoginViewModel_WithValidEmailAndPassword_IsValid()
    {
        // Arrange
        var model = new LoginViewModel
        {
            Email = "student@iskolarngbayan.pup.edu.ph",
            Password = "Password1!"
        };

        // Act
        var errors = Validate(model);

        // Assert
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void LoginViewModel_WithMissingPassword_IsInvalid()
    {
        // Arrange
        var model = new LoginViewModel
        {
            Email = "student@iskolarngbayan.pup.edu.ph",
            Password = string.Empty
        };

        // Act
        var errors = Validate(model);

        // Assert
        Assert.That(errors, Is.Not.Empty);
        Assert.That(
            errors.SelectMany(error => error.MemberNames),
            Does.Contain(nameof(LoginViewModel.Password)));
    }

    [TestCase("not-an-email")]
    [TestCase("")]
    public void LoginViewModel_WithInvalidEmail_IsInvalid(string email)
    {
        // Arrange
        var model = new LoginViewModel
        {
            Email = email,
            Password = "Password1!"
        };

        // Act
        var errors = Validate(model);

        // Assert
        Assert.That(errors, Is.Not.Empty);
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            validateAllProperties: true);
        return results;
    }
}

public class SupportTicketServiceTests
{
    [Test]
    public void FormatFullName_WithCompleteName_UsesMiddleName()
    {
        // Arrange
        var user = new AppUser
        {
            FirstName = "Juan",
            MiddleName = "Santos",
            LastName = "Dela Cruz"
        };

        // Act
        var result = SupportTicketService.FormatFullName(user);

        // Assert
        Assert.That(result, Is.EqualTo("Juan Santos Dela Cruz"));
    }

    [Test]
    public void FormatFullName_WithBlankMiddleName_DoesNotAddExtraSpaces()
    {
        // Arrange
        var user = new AppUser
        {
            FirstName = "Juan",
            MiddleName = " ",
            LastName = "Dela Cruz"
        };

        // Act
        var result = SupportTicketService.FormatFullName(user);

        // Assert
        Assert.That(result, Is.EqualTo("Juan Dela Cruz"));
    }
}

public class RequestValidationTests
{
    [TestCase("PASSED")]
    [TestCase("FAILED")]
    public void CourseTagRequest_WithAllowedStatus_IsValid(string status)
    {
        // Arrange
        var request = new CourseTagRequest { Status = status };

        // Act
        var isValid = TryValidate(request);

        // Assert
        Assert.That(isValid, Is.True);
    }

    [TestCase("")]
    [TestCase("pending")]
    [TestCase("PASSED_FAILED")]
    public void CourseTagRequest_WithUnexpectedStatus_IsInvalid(string status)
    {
        // Arrange
        var request = new CourseTagRequest { Status = status };

        // Act
        var isValid = TryValidate(request);

        // Assert
        Assert.That(isValid, Is.False);
    }

    [Test]
    public void TermUpdateRequest_WithoutSemesterOrSchoolYear_IsInvalid()
    {
        // Arrange
        var request = new TermUpdateRequest
        {
            Semester = string.Empty,
            SchoolYear = string.Empty
        };

        // Act
        var isValid = TryValidate(request);

        // Assert
        Assert.That(isValid, Is.False);
    }

    private static bool TryValidate(object model)
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            results,
            validateAllProperties: true);
    }
}
