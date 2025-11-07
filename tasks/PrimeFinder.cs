namespace tasks;

/// <summary>
/// Here you should implement the Sieve of Eratosthenes algorithm to find all prime numbers up to a given upper bound.
/// </summary>
public static class PrimeFinder
{
    public static IEnumerable<int> SieveOfEratosthenes(int upperBound)
    {
        if (upperBound < 2)
            yield break;
        bool[] sieve = new bool[upperBound+1];
        for (int i = 2; i <= upperBound; i++)
            sieve[i] = true;
        
        for (int i = 2; i * i <= upperBound; i++)
        {
            if (sieve[i] == true)
            {
                for (int j = i * i; j <= upperBound; j += i)
                {
                    sieve[j] = false;
                }
            }
        }
        // sprawdz ktore sa pierwsze
        for (int i = 2; i <= upperBound; i++)
        {
            if (sieve[i] == true)
                yield return i;
        }
    }
}