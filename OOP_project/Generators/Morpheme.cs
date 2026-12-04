
using OOP_project.Data;
using OOP_project.Models;
using OOP_project.Systems;
using System.Text;

public abstract class Morpheme
{
    protected readonly Database _database;

    protected Morpheme(Database database)
    {
        _database = database;
    }

    protected List<AlphabetLetter> GetAlphabet()
    {
        var phoneticSystem = new PhoneticSystem(_database);
        var alphabet = phoneticSystem.readtable();

        if (alphabet.Count == 0)
            throw new InvalidOperationException(
                "Alphabet is empty. Generate alphabet first.");

        return alphabet;
    }

    protected string GetRandomSymbol()
    {
        var alphabet = GetAlphabet();

        int index = Random.Shared.Next(alphabet.Count);

        return alphabet[index].Symbol;
    }


    protected string GenerateMorpheme()
    {
        int length = GetRandomLength();

        var alphabet = GetAlphabet();

        var result = new StringBuilder();

        for (int i = 0; i < length; i++)
        {
            int index = Random.Shared.Next(alphabet.Count);
            result.Append(alphabet[index].Symbol);
        }

        return result.ToString();
    }


    protected abstract int GetRandomLength();
}
