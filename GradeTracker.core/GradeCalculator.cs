namespace GradeTracker.Core;
/* Name: Nevyle Chinda
 * Filename: GradeCalculator.cs
 * Description: This class contains methods for calculating letter grades, averages, and pass/fail status based on percentages.
 * Date: 2026-12-16
 */

public class GradeCalculator
{
    // Turns a percentage into a letter grade.
    public string ToLetter(double percent)
    {
        if (percent < 0 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent), "Percent must be between 0 and 100.");

        if (percent >= 90) return "A+";
        if (percent >= 80) return "A";
        if (percent >= 70) return "B";
        if (percent >= 60) return "C";
        if (percent >= 50) return "D";
        return "F";
    }

    // Adds up the scores and divides by how many there are.
    public double Average(List<double> scores)
    {
        if (scores.Count == 0)
            throw new ArgumentException("Provide at least one score.", nameof(scores));

        double total = 0;
        foreach (double score in scores)
        {
            total += score;
        }
        return total / scores.Count;
    }

    // Anything that is not an F is a pass.
    public bool IsPassing(double percent)
    {
        return ToLetter(percent) != "F";
    }

    // Returns the largest score in the list.
    public double Highest(List<double> scores)
    {
        if (scores.Count == 0)
            throw new ArgumentException("Provide at least one score.", nameof(scores));

        double highest = scores[0];
        foreach (double score in scores)
        {
            if (score > highest)
            {
                highest = score;
            }
        }
        return highest;
    }
}