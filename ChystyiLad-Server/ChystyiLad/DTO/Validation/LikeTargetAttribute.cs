using ChystyiLad.DTO.Like;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.DTO.Validation
{
    [AttributeUsage(AttributeTargets.Class)]
    public class LikeTargetAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var dto = value as LikeCreateDto;

            if (dto == null)
            {
                return ValidationResult.Success;
            }

            if (dto.PostId.HasValue && dto.CommentId.HasValue)
            {
                return new ValidationResult("You cannot like both a Post and a Comment simultaneously. Please choose one.");
            }

            if (!dto.PostId.HasValue && !dto.CommentId.HasValue)
            {
                return new ValidationResult("You must provide either a PostId or a CommentId.");
            }

            return ValidationResult.Success;
        }
    }
}
