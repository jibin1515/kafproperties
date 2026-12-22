using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class SectionToggleHeaderModel
    {
        public string SectionKey { get; set; } = string.Empty;
        public int Order { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? ActionUrl { get; set; }
        public string? ActionLabel { get; set; }
    }

    public class ImageUploadFieldModel
    {
        public string Label { get; set; } = "Image";
        public string FileInputName { get; set; } = "ImageFile";
        public string FileInputId { get; set; } = "imageFile";
        public string PreviewContainerId { get; set; } = "imagePreviewContainer";
        public string PreviewImgId { get; set; } = "imagePreview";
        public string RemoveButtonId { get; set; } = "removeImageButton";
        public string RemoveInputName { get; set; } = "removeImage";
        public string RemoveInputId { get; set; } = "removeImage";
        public string? ExistingPath { get; set; }
        public string? Accept { get; set; } = "image/*";
        public bool AllowVideoPreview { get; set; }
        public bool IsSingleImageStandard { get; set; }
        public string? HelpText { get; set; }
    }

    public class TableRowActionsModel
    {
        public int Id { get; set; }
        public string EditAction { get; set; } = string.Empty;
        public string DeleteAction { get; set; } = string.Empty;
    }

    public class AdminLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Current password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "New password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class ToggleSectionRequest
    {
        public string SectionKey { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
