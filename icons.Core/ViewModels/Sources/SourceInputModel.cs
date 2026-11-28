using System.ComponentModel.DataAnnotations;
using static icons.Data.Constants.ValidationConstants;

namespace icons.Core.ViewModels.Sources
{
    public class SourceInputModel
    {
        [Required(ErrorMessage = "Въведи източника")]
        [StringLength(SourceNameMaxLength, MinimumLength = SourceNameMinLength, ErrorMessage = "Дължината трябва да е между {2} и {1} символа")]
        public string Name
        {
            get; set;
        } = null!;

        [Required(ErrorMessage = "Въведи връзка")]
        [MaxLength(SourceUrlMaxLength)]
        public string SourceUrl
        {
            get; set;
        } = null!;

        public int IconId
        {
            get; set;
        }
    }
}
