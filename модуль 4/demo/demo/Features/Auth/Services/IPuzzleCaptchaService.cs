using System.Collections.Generic;

namespace demo.Features.Auth.Services
{
    public interface IPuzzleCaptchaService
    {
        int[] CreateShuffledPositions();

        bool IsSolved(IReadOnlyList<int> positions);
    }
}
