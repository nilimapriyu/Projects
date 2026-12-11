using System.Text;
using AutoMapper;
using FinDavos.Data.Application.Mappings;
using FinDavos.Data.Application.Services;
using FinDavos.Data.Infrastructure.Persistence;
using FinDavos.Data.Infrastructure.Repositories;
using FinDavos.Data.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FinDavos.Data.Tests;

public class DatasetServiceTests : IDisposable
{
    private readonly DataDbContext _db;
    private readonly string _tempDir;
    private readonly DatasetService _sut;

    public DatasetServiceTests()
    {
        var options = new DbContextOptionsBuilder<DataDbContext>()
            .UseInMemoryDatabase($"DataTestDb_{Guid.NewGuid()}")
            .Options;

        _db = new DataDbContext(options);
        _db.Database.EnsureCreated();

        _tempDir = Path.Combine(Path.GetTempPath(), $"FinDavosTests_{Guid.NewGuid()}");
        var mapper = new MapperConfiguration(
            cfg => cfg.AddProfile<DataMappingProfile>(),
            NullLoggerFactory.Instance).CreateMapper();

        _sut = new DatasetService(
            new DatasetRepository(_db),
            new CsvExcelDatasetParser(),
            new LocalFileStorageService(_tempDir),
            mapper);
    }

    [Fact]
    public async Task UploadAsync_ParsesCsvSchemaAndPreviewRows()
    {
        var csv = "Region,Revenue,Active\nNorth,12500.50,true\nSouth,9800.00,false\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploaded = await _sut.UploadAsync(stream, "revenue.csv", "Global Revenue", false, "owner-1");

        Assert.Equal("Global Revenue", uploaded.Name);
        Assert.Equal(2, uploaded.RowCount);
        Assert.Equal(3, uploaded.Columns.Count);
        Assert.Equal("string", uploaded.Columns[0].DataType);
        Assert.Equal("number", uploaded.Columns[1].DataType);
        Assert.Equal("boolean", uploaded.Columns[2].DataType);

        var preview = await _sut.PreviewAsync(uploaded.Id, "owner-1", isAdmin: false);
        Assert.Equal(2, preview.Rows.Count);
    }

    [Fact]
    public async Task UploadAsync_RejectsUnsupportedExtension()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("bad"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.UploadAsync(stream, "malware.exe", null, false, "owner-1"));
    }

    [Fact]
    public async Task UploadAsync_RejectsEmptyFile()
    {
        using var stream = new MemoryStream([]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.UploadAsync(stream, "empty.csv", null, false, "owner-1"));
    }

    [Fact]
    public async Task PreviewAsync_BlocksUnauthorizedUserOnPrivateDataset()
    {
        var csv = "Region,Revenue\nEMEA,5000\n";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var uploaded = await _sut.UploadAsync(stream, "emea.csv", null, isShared: false, "owner-1");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.PreviewAsync(uploaded.Id, "other-user", isAdmin: false));
    }

    public void Dispose()
    {
        _db.Dispose();
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
