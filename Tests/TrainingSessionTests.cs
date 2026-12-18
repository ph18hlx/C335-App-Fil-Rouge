using app_fil_rouge.Logic;
using app_fil_rouge.Models;

namespace app_fil_rouge.Tests;

public class TrainingSessionTests
{
    private static List<Exercise> CreateExercises(int count) =>
        Enumerable.Range(1, count)
            .Select(i => new Exercise { Id = i, Name = $"Exercice {i}", Instruction = $"Consigne {i}" })
            .ToList();

    [Fact]
    public void SuccessRate_Is_100_Percent_When_No_Skips()
    {
        TrainingSession session = new(CreateExercises(3));

        session.MarkDone();
        session.MarkDone();
        session.MarkDone();

        Assert.True(session.IsFinished);
        Assert.Equal(3, session.Summary.FirstTrySuccessCount);
        Assert.Equal(100, session.Summary.SuccessPercent);
    }

    [Fact]
    public void SuccessRate_Counts_Only_First_Try_Successes()
    {
        // 4 exercices, 1 est passé une fois → 3 réussis du premier coup sur 4 = 75 %
        TrainingSession session = new(CreateExercises(4));

        session.MarkSkipped();   // le 1er exercice part en fin de file
        session.MarkDone();
        session.MarkDone();
        session.MarkDone();
        session.MarkDone();      // l'exercice passé revient et est fait

        Assert.True(session.IsFinished);
        Assert.Equal(3, session.Summary.FirstTrySuccessCount);
        Assert.Equal(75, session.Summary.SuccessPercent);
    }

    [Fact]
    public void Hardest_Exercise_Is_The_Most_Skipped()
    {
        TrainingSession session = new(CreateExercises(2));
        Exercise first = session.CurrentExercise!;

        session.MarkSkipped();            // first : 1 passage
        Exercise second = session.CurrentExercise!;
        session.MarkDone();               // second fait du premier coup
        Assert.Same(first, session.CurrentExercise);
        session.MarkSkipped();            // first : 2 passages
        session.MarkDone();               // first enfin fait

        Assert.NotSame(first, second);
        Assert.Equal(first.Name, session.Summary.HardestExerciseName);
        Assert.Equal(2, session.Summary.HardestSkipCount);
    }

    [Fact]
    public void No_Hardest_Exercise_When_Nothing_Was_Skipped()
    {
        TrainingSession session = new(CreateExercises(2));
        session.MarkDone();
        session.MarkDone();

        Assert.Null(session.Summary.HardestExerciseName);
        Assert.Equal(0, session.Summary.HardestSkipCount);
    }

    [Fact]
    public void Skipped_Exercise_Goes_Back_To_The_End_Of_The_Queue()
    {
        TrainingSession session = new(CreateExercises(3));
        Exercise skipped = session.CurrentExercise!;

        session.MarkSkipped();

        Assert.Equal(3, session.RemainingCount);            // toujours dans la file
        Assert.NotSame(skipped, session.CurrentExercise);   // n'est plus l'exercice courant
        session.MarkDone();
        session.MarkDone();
        Assert.Same(skipped, session.CurrentExercise);      // revient en dernier
        Assert.Equal(1, session.GetSkipCount(skipped));
    }

    [Fact]
    public void Done_Exercise_Never_Comes_Back()
    {
        TrainingSession session = new(CreateExercises(3));
        Exercise done = session.CurrentExercise!;

        session.MarkDone();

        Assert.Equal(2, session.RemainingCount);
        while (!session.IsFinished)
        {
            Assert.NotSame(done, session.CurrentExercise);
            session.MarkDone();
        }
    }

    [Fact]
    public void Session_Contains_All_Exercises_In_A_Shuffled_Order()
    {
        List<Exercise> exercises = CreateExercises(10);

        // Graine fixe : le mélange est reproductible dans le test
        TrainingSession session = new(exercises, new Random(42));

        Assert.Equal(10, session.TotalCount);
        Assert.Equal(exercises.Select(e => e.Id).OrderBy(id => id),
                     session.InitialOrder.Select(e => e.Id).OrderBy(id => id));
        Assert.NotEqual(exercises.Select(e => e.Id), session.InitialOrder.Select(e => e.Id));
    }

    [Fact]
    public void Duration_Is_Measured_From_Start_To_Last_Done()
    {
        DateTime now = new(2026, 12, 2, 10, 0, 0);
        TrainingSession session = new(CreateExercises(1), clock: () => now);

        now = now.AddMinutes(2).AddSeconds(5);
        session.MarkDone();
        now = now.AddMinutes(10);   // le temps qui passe après la fin ne compte plus

        Assert.Equal(TimeSpan.FromSeconds(125), session.Summary.Duration);
        Assert.Equal("02:05", session.Summary.DurationText);
    }

    [Fact]
    public void Actions_Are_Refused_When_Session_Is_Finished()
    {
        TrainingSession session = new(CreateExercises(1));
        session.MarkDone();

        Assert.Throws<InvalidOperationException>(() => session.MarkDone());
        Assert.Throws<InvalidOperationException>(() => session.MarkSkipped());
    }
}
