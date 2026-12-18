using app_fil_rouge.Logic;

namespace app_fil_rouge.Tests;

public class HealthCalculatorTests
{
    [Fact]
    public void Bmi_Is_Weight_Divided_By_Height_Squared()
    {
        // 70 kg / (1.75 m)² = 22.86
        double bmi = HealthCalculator.CalculateBmi(70, 175);

        Assert.Equal(22.86, bmi, precision: 2);
    }

    [Theory]
    [InlineData(17.0, BmiCategory.Underweight)]
    [InlineData(18.5, BmiCategory.Normal)]
    [InlineData(24.9, BmiCategory.Normal)]
    [InlineData(25.0, BmiCategory.Overweight)]
    [InlineData(30.0, BmiCategory.Obese)]
    public void Bmi_Category_Respects_Thresholds(double bmi, BmiCategory expected)
    {
        Assert.Equal(expected, HealthCalculator.GetBmiCategory(bmi));
    }

    [Fact]
    public void Max_Heart_Rate_Is_220_Minus_Age()
    {
        Assert.Equal(190, HealthCalculator.CalculateMaxHeartRate(30));
    }

    [Fact]
    public void Heart_Rate_Zones_Are_Percentages_Of_Max()
    {
        // Âge 20 → FC max 200 → zones 100-120, 120-140, 140-160, 160-180
        var zones = HealthCalculator.GetHeartRateZones(20);

        Assert.Equal(4, zones.Count);
        Assert.Equal(("Échauffement", 100, 120), (zones[0].Name, zones[0].MinBpm, zones[0].MaxBpm));
        Assert.Equal(("Endurance", 120, 140), (zones[1].Name, zones[1].MinBpm, zones[1].MaxBpm));
        Assert.Equal(("Aérobie", 140, 160), (zones[2].Name, zones[2].MinBpm, zones[2].MaxBpm));
        Assert.Equal(("Intensif", 160, 180), (zones[3].Name, zones[3].MinBpm, zones[3].MaxBpm));
    }

    [Fact]
    public void Validation_Accepts_Plausible_Values_With_Comma()
    {
        var errors = HealthCalculator.Validate("72,5", "180", "30", out double w, out double h, out int a);

        Assert.Empty(errors);
        Assert.Equal(72.5, w);
        Assert.Equal(180, h);
        Assert.Equal(30, a);
    }

    [Fact]
    public void Validation_Rejects_Implausible_Or_Missing_Values()
    {
        var errors = HealthCalculator.Validate("5", "abc", "", out _, out _, out _);

        Assert.Equal(3, errors.Count);
    }
}
