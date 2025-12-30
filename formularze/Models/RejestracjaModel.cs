using System.ComponentModel.DataAnnotations;

namespace formularze.Models
{
    public enum Miasta
    {
        Warszawa,
        Krakow,
        Gdansk,
        Wroclaw,
        Poznan
    }

    public class RejestracjaModel
    {
        [Display(Name = "Imię")]
        [Required(ErrorMessage = "Imię jest wymagane")]
        [MinLength(2, ErrorMessage = "Imię musi mieć co najmniej 2 znaki")]
        public string Imie { get; set; }

        [Display(Name = "Nazwisko")]
        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        [MinLength(2, ErrorMessage = "Nazwisko musi mieć co najmniej 2 znaki")]
        public string Nazwisko { get; set; }

        [Display(Name = "Adres e-mail")]
        [Required(ErrorMessage = "Email jest wymagany")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail")]
        public string Email { get; set; }

        [Display(Name = "Hasło")]
        [Required(ErrorMessage = "Hasło jest wymagane")]
        [MinLength(8, ErrorMessage = "Hasło musi mieć minimum 8 znaków")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$", ErrorMessage = "Hasło musi mieć min. 8 znaków, 1 dużą literę, 1 małą literę i 1 cyfrę")]
        [DataType(DataType.Password)]
        public string Haslo { get; set; }

        [Display(Name = "Potwierdź hasło")]
        [Required(ErrorMessage = "Potwierdzenie hasła jest wymagane")]
        [Compare("Haslo", ErrorMessage = "Hasła muszą być identyczne")]
        [DataType(DataType.Password)]
        public string PotwierdzenieHasla { get; set; }

        [Display(Name = "Nr telefonu")]
        [Phone(ErrorMessage = "Niepoprawny format telefonu")]
        public string NrTelefonu { get; set; }

        [Display(Name = "Wiek")]
        [Range(10, 80, ErrorMessage = "Wiek musi być między 10 a 80 lat")]
        public int Wiek { get; set; }

        [Display(Name = "Miasto")]
        public Miasta Miasto { get; set; }
    }
}