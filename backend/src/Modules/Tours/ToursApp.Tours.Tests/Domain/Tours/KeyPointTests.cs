using System.Security.Cryptography;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Tests.Domain.Tours;

public class KeyPointTests
{
    [Fact]
    public void Creates_key_point_when_data_is_valid()
    {
        var keyPoint = new KeyPoint(
            "Petrovaradin Fortress",
            "Historical fortress in Novi Sad.",
            "images/fortress.jpg",
            45.2520,
            19.8625,
            1);

        Assert.Equal("Petrovaradin Fortress", keyPoint.Name);
        Assert.Equal("Historical fortress in Novi Sad.", keyPoint.Description);
        Assert.Equal("images/fortress.jpg", keyPoint.ImageUrl);
        Assert.Equal(45.2520, keyPoint.Latitude);
        Assert.Equal(19.8625, keyPoint.Longitude);
        Assert.Equal(1, keyPoint.TourId);
    }

    [Fact]
    public void Throws_exception_when_name_is_empty()
    {
        Assert.Throws<ArgumentException>(() =>
            new KeyPoint(
                "",
                "Description",
                "images/test.jpg",
                45.2520,
                19.8625,
                1));
    }

    [Fact]
    public void Throws_exception_when_description_is_empty()
    {
        Assert.Throws<ArgumentException>(() =>
            new KeyPoint(
                "Key point",
                "",
                "images/test.jpg",
                45.2520,
                19.8625,
                1));
    }

    [Fact]
    public void Throws_exception_when_image_url_is_empty()
    {
        Assert.Throws<ArgumentException>(() =>
            new KeyPoint(
                "Key point",
                "Description",
                "",
                45.2520,
                19.8625,
                1));
    }

    [Fact]
    public void Throws_exception_when_tour_id_is_invalid()
    {
        Assert.Throws<ArgumentException>(() =>
            new KeyPoint(
                "Key point",
                "Description",
                "images/test.jpg",
                45.2520,
                19.8625,
                0));
    }
}