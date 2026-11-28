using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using icons.Data.Common;
using static icons.Data.Constants.ValidationConstants;

namespace icons.Data.Models
{
    public class Source : IEntity
    {
        [Key]
        public int Id
        {
            get; set;
        }

        [Required]
        [MaxLength(SourceNameMaxLength)]
        public string Name
        {
            get; set;
        } = null!;

        [Required]
        [MaxLength(SourceUrlMaxLength)]
        public string SourceUrl
        {
            get; set;
        } = null!;

        [Required]
        public string UserId
        {
            get; set;
        } = null!;

        [ForeignKey(nameof(Icon))]
        public int IconId
        {
            get; set;
        }

        public virtual Icon Icon
        {
            get; set;
        } = null!;
    }
}
