using FluentValidation;
using  SchoolManagement.Application.Students.Commands;
namespace SchoolManagement.Application.Common.Validators;

public class CreateStudentCommandValidator
    : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentCommandValidator()
    {
        
        // Personal Information
       

        RuleFor(x => x.Dto.FullName)
            .NotEmpty()
            .WithMessage("Full name is required.")
            .MaximumLength(100)
            .WithMessage("Full name cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Gender)
            .NotEmpty()
            .WithMessage("Gender is required.")
            .Must(g =>
                g.Equals("Male", StringComparison.OrdinalIgnoreCase) ||
                g.Equals("Female", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Gender must be Male or Female.");

        RuleFor(x => x.Dto.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date of birth is required.")
            .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth must be in the past.");

       
        // Student Phone
        

        RuleFor(x => x.Dto.PhoneNumber)
            .Matches(@"^(09|07)\d{8}$|^\+251(9|7)\d{8}$")
            .WithMessage(
                "Invalid Phone Number! " 
                )
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.PhoneNumber));

      
        // Student Email
     

        RuleFor(x => x.Dto.Email)
            .EmailAddress()
            .WithMessage("Email address is not valid.")
            .MaximumLength(150)
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.Email));

       
        // Address
      

        RuleFor(x => x.Dto.Address)
            .MaximumLength(250)
            .WithMessage("Address cannot exceed 250 characters.")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.Address));


        
        // Father Information
    

        RuleFor(x => x.Dto.FatherName)
            .MaximumLength(100)
            .WithMessage("Father name cannot exceed 100 characters.")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.FatherName));

        RuleFor(x => x.Dto.FatherPhone)
            .Matches(@"^(09|07)\d{8}$|^\+251(9|7)\d{8}$")
            .WithMessage(
                "Invalid Phone Number! " )
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.FatherPhone));

        RuleFor(x => x.Dto.FatherEmail)
            .EmailAddress()
            .WithMessage("Father email address is not valid.")
            .MaximumLength(150)
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.FatherEmail));


     
        // Mother Information
       

        RuleFor(x => x.Dto.MotherName)
            .MaximumLength(100)
            .WithMessage("Mother name cannot exceed 100 characters.")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.MotherName));

        RuleFor(x => x.Dto.MotherPhone)
            .Matches(@"^(09|07)\d{8}$|^\+251(9|7)\d{8}$")
            .WithMessage(
                "Invalid Phone Number! " 
                )
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.MotherPhone));

        RuleFor(x => x.Dto.MotherEmail)
            .EmailAddress()
            .WithMessage("Mother email address is not valid.")
            .MaximumLength(150)
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.MotherEmail));


        
        // Guardian Information
        

        RuleFor(x => x.Dto.GuardianName)
            .MaximumLength(100)
            .WithMessage("Guardian name cannot exceed 100 characters.")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.GuardianName));

        RuleFor(x => x.Dto.GuardianPhone)
            .Matches(@"^(09|07)\d{8}$|^\+251(9|7)\d{8}$")
            .WithMessage(
                "Invalid Phone Number!" 
                )
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.GuardianPhone));

        RuleFor(x => x.Dto.GuardianEmail)
            .EmailAddress()
            .WithMessage("Guardian email address is not valid.")
            .MaximumLength(150)
            .When(x =>
                !string.IsNullOrWhiteSpace(x.Dto.GuardianEmail));


        
        // Academic Information
      

        RuleFor(x => x.Dto.AdmissionDate)
            .NotEmpty()
            .WithMessage("Admission date is required.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Admission date cannot be in the future.");
    }
}