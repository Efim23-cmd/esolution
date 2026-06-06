namespace validator
{
    public class FioValidationResult
    {
        public FioValidationResult(string resultBySymbols, string resultByDigits)
        {
            ResultBySymbols = resultBySymbols;
            ResultByDigits = resultByDigits;
        }

        public string ResultBySymbols { get; }

        public string ResultByDigits { get; }
    }
}
