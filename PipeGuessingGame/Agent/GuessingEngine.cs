using System;
using System.Threading.Tasks;

public class GuessingEngine
{
    private Random rnd;

    public GuessingEngine()
    {
        rnd = new Random(Guid.NewGuid().GetHashCode());
    }

    public async Task<int> GuessNumberAsync(int target)
    {
        int guess;

        do
        {
            guess = rnd.Next(1, 1001);

            await Task.Delay(1);

        } while (guess != target);

        return guess;
    }
}