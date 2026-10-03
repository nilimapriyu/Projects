using BE.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System.Text;

namespace BE.Tests.Controllers;

[TestFixture]
public class UploadsControllerTests
{
    private Mock<IWebHostEnvironment> _environmentMock;
    private UploadsController _controller;
    private string _testRootPath;

    [SetUp]
    public void Setup()
    {
        _testRootPath = Path.Combine(Path.GetTempPath(), "BE_Tests_Wwwroot_" + Guid.NewGuid());
        Directory.CreateDirectory(Path.Combine(_testRootPath, "uploads"));

        _environmentMock = new Mock<IWebHostEnvironment>();
        _environmentMock.Setup(e => e.WebRootPath).Returns(_testRootPath);

        _controller = new UploadsController(_environmentMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "http";
        httpContext.Request.Host = new HostString("localhost", 5000);
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_testRootPath))
        {
            try
            {
                Directory.Delete(_testRootPath, recursive: true);
            }
            catch { }
        }
    }

    [Test]
    public void GetUploadedFile_WhenFileDoesNotExist_ReturnsNotFound()
    {
        // Act
        var result = _controller.GetUploadedFile("non-existent-file.png");

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public void GetUploadedFile_WhenFileExists_ReturnsPhysicalFileResult()
    {
        // Arrange
        var testFile = Path.Combine(_testRootPath, "uploads", "test-image.png");
        File.WriteAllText(testFile, "dummy image content");

        // Act
        var result = _controller.GetUploadedFile("test-image.png");

        // Assert
        Assert.That(result, Is.InstanceOf<PhysicalFileResult>());
        var physicalResult = (PhysicalFileResult)result;
        Assert.That(physicalResult.ContentType, Is.EqualTo("image/png"));
    }

    [Test]
    public async Task UploadImage_WhenModelOrFileNullOrEmpty_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.UploadImage(null!);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UploadImage_WhenInvalidExtension_ReturnsBadRequest()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("test.exe");
        fileMock.Setup(f => f.Length).Returns(100);

        var model = new ImageUploadModel { File = fileMock.Object };

        // Act
        var result = await _controller.UploadImage(model);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UploadImage_WhenFileSizeExceedsLimit_ReturnsBadRequest()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("large.png");
        fileMock.Setup(f => f.Length).Returns(10 * 1024 * 1024); // 10MB > 5MB limit

        var model = new ImageUploadModel { File = fileMock.Object };

        // Act
        var result = await _controller.UploadImage(model);

        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task UploadImage_WhenValidFile_SavesAndReturnsOkWithUrl()
    {
        // Arrange
        var content = "dummy image data";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.FileName).Returns("photo.jpg");
        fileMock.Setup(f => f.Length).Returns(stream.Length);
        fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns<Stream, CancellationToken>((s, c) => stream.CopyToAsync(s, c));

        var model = new ImageUploadModel { File = fileMock.Object };

        // Act
        var result = await _controller.UploadImage(model);

        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.Not.Null);
    }
}
