using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BE.Entities;

/// <summary>
/// HIGH-THROUGHPUT PATTERN: Order Event Log Table
/// 
/// This table is NOT written synchronously via EF Core SaveChanges() on every API request.
/// Instead, Kafka consumer accumulates events in memory batches and bulk-inserts them
/// via SqlBulkCopy — a single DB round-trip for thousands of rows.
///
/// Performance comparison:
///   EF Core SaveChanges() per row : ~5ms/row → 1M rows = 83 minutes
///   SqlBulkCopy batch of 10,000   : ~200ms   → 1M rows = 20 seconds
///
/// This table serves as the analytics / audit event log for all order lifecycle events.
/// </summary>
[Table("OrderEventLogs")]
public class OrderEventLogEntity
{
    [Key]
    public long Id { get; set; }          // BIGINT IDENTITY — auto-increment, no GUID for insert speed

    [Required]
    [StringLength(50)]
    public string EventType { get; set; } = string.Empty;   // OrderPlaced, OrderClaimed, etc.

    [Required]
    public Guid OrderId { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public Guid? CustomerId { get; set; }
    public Guid? RestaurantId { get; set; }
    public Guid? DeliveryPartnerId { get; set; }

    [Required]
    public DateTime EventTimestamp { get; set; }    // Time the Kafka event was raised

    [Required]
    public DateTime InsertedAt { get; set; }        // Time we bulk-inserted into DB (for lag tracking)

    [StringLength(50)]
    public string KafkaTopic { get; set; } = string.Empty;

    public int KafkaPartition { get; set; }
    public long KafkaOffset { get; set; }
}
