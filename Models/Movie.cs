using System.ComponentModel.DataAnnotations;

namespace mvc
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва фільму обов'язкова")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Назва має містити від 1 до 100 символів")]
        [Display(Name = "Назва фільму")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Ім'я режисера обов'язкове")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я режисера має містити від 2 до 50 символів")]
        [Display(Name = "Режисер")]
        public string? Director { get; set; }

        [Required(ErrorMessage = "Жанр фільму обов'язковий")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Жанр має містити від 3 до 30 символів")]
        [Display(Name = "Жанр")]
        public string? Genre { get; set; }

        [Required(ErrorMessage = "Дата релізу обов'язкова")]
        [Display(Name = "Дата релізу")]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "URL постера")]
        public string? Poster { get; set; }

        [Display(Name = "URL трейлера")]
        public string? Teaser { get; set; }

        [Required(ErrorMessage = "Опис фільму обов'язковий")]
        [StringLength(1000, MinimumLength = 20, ErrorMessage = "Опис має містити від 20 до 1000 символів")]
        [Display(Name = "Опис фільму")]
        public string? Description { get; set; }

    }
}