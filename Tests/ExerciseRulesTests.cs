using app_fil_rouge.Logic;
using app_fil_rouge.Models;

namespace app_fil_rouge.Tests;

/// <summary>Validation du formulaire et filtre de la liste.</summary>
public class ExerciseRulesTests
{
    [Fact]
    public void Validation_Refuses_Empty_Text()
    {
        Assert.Equal("Le nom est obligatoire.", ExerciseValidator.ValidateText("   ", "Le nom"));
    }

    [Fact]
    public void Validation_Refuses_More_Than_255_Characters()
    {
        string tooLong = new('a', 256);

        string? error = ExerciseValidator.ValidateText(tooLong, "La consigne");

        Assert.NotNull(error);
        Assert.Contains("255", error);
    }

    [Fact]
    public void Validation_Accepts_Exactly_255_Characters_And_Optional_Empty()
    {
        Assert.Null(ExerciseValidator.ValidateText(new string('a', 255), "Le nom"));
        Assert.Null(ExerciseValidator.ValidateText("", "Le champ muscles", required: false));
    }

    [Fact]
    public void Filter_Searches_Name_Or_Instruction_Case_Insensitive()
    {
        List<Exercise> all = new()
        {
            new Exercise { Id = 1, Name = "Squats", Instruction = "Fléchir les genoux", Type = ExerciseTypes.Strength },
            new Exercise { Id = 2, Name = "Pompes", Instruction = "Bras tendus", Type = ExerciseTypes.Strength },
            new Exercise { Id = 3, Name = "Étirement", Instruction = "Tendre la JAMBE", Type = ExerciseTypes.Stretching }
        };

        Assert.Equal(new[] { 1 }, ExerciseFilter.Apply(all, "SQUA", null).Select(e => e.Id));
        Assert.Equal(new[] { 3 }, ExerciseFilter.Apply(all, "jambe", null).Select(e => e.Id));
        Assert.Equal(3, ExerciseFilter.Apply(all, "", null).Count);
        Assert.Equal(new[] { 1, 2 }, ExerciseFilter.Apply(all, null, ExerciseTypes.Strength).Select(e => e.Id));
    }
}
