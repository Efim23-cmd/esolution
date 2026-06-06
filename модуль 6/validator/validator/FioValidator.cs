using System.Linq;

namespace validator
{
    public interface IFioValidator
    {
        FioValidationResult Validate(string fio);
    }

    public class FioValidator : IFioValidator
    {
        public FioValidationResult Validate(string fio)
        {
            fio = fio ?? string.Empty;

            var resultBySymbols = GetResultBySymbols(fio);
            var resultByDigits = GetResultByDigits(fio);

            return new FioValidationResult(resultBySymbols, resultByDigits);
        }

        private string GetResultBySymbols(string fio)
        {
            var hasInvalidChars = fio.Any(ch => !char.IsLetter(ch) && ch != ' ' && ch != '-');

            return hasInvalidChars ? "ФИО содержит запрещенные символы" : "Данные корректны";
        }

        private string GetResultByDigits(string fio)
        {
            var hasDigit = fio.Any(char.IsDigit);

            return hasDigit ? "ФИО содержит цифры" : "Данные корректны";
        }
    }
}
