using BookTracker.Application.Services;
using Xunit;

namespace BookTracker.Application.Tests;

public class VectorMathTests
{
    [Fact]
    public void CosineSimilarity_IdenticalVectors_ReturnsOne()
    {
        var v1 = new float[] { 1f, 2f, 3f };
        var v2 = new float[] { 1f, 2f, 3f };

        var score = VectorMath.CosineSimilarity(v1, v2);

        Assert.Equal(1.0, score, precision: 6);
    }

    [Fact]
    public void CosineSimilarity_OrthogonalVectors_ReturnsZero()
    {
        var v1 = new float[] { 1f, 0f, 0f };
        var v2 = new float[] { 0f, 1f, 0f };

        var score = VectorMath.CosineSimilarity(v1, v2);

        Assert.Equal(0.0, score, precision: 6);
    }

    [Fact]
    public void CosineSimilarity_OppositeVectors_ReturnsMinusOne()
    {
        var v1 = new float[] { 2f, 0f };
        var v2 = new float[] { -2f, 0f };

        var score = VectorMath.CosineSimilarity(v1, v2);

        Assert.Equal(-1.0, score, precision: 6);
    }

    [Fact]
    public void CosineSimilarity_EmptyOrDifferentLengths_ReturnsZero()
    {
        Assert.Equal(0.0, VectorMath.CosineSimilarity([], []));
        Assert.Equal(0.0, VectorMath.CosineSimilarity([1f, 2f], [1f]));
    }

    [Fact]
    public void CosineSimilarity_ZeroMagnitudeVector_ReturnsZero()
    {
        var zero = new float[] { 0f, 0f, 0f };
        var other = new float[] { 1f, 2f, 3f };

        Assert.Equal(0.0, VectorMath.CosineSimilarity(zero, other));
    }
}
