using System;
using System.Collections.Generic;
using System.Linq;

namespace demo.Features.Auth.Services
{
    public class PuzzleCaptchaService : IPuzzleCaptchaService
    {
        private static readonly int[] CorrectPositions = { 0, 1, 2, 3 };
        private readonly Random _random = new Random();

        public int[] CreateShuffledPositions()
        {
            var positions = CorrectPositions.ToArray();

            do
            {
                for (var index = positions.Length - 1; index > 0; index--)
                {
                    var swapIndex = _random.Next(index + 1);
                    var buffer = positions[index];
                    positions[index] = positions[swapIndex];
                    positions[swapIndex] = buffer;
                }
            }
            while (positions.SequenceEqual(CorrectPositions));

            return positions;
        }

        public bool IsSolved(IReadOnlyList<int> positions)
        {
            return positions.SequenceEqual(CorrectPositions);
        }
    }
}
