# Comprehensive .NET, OOPS, Kafka, SQL & High-Concurrency Interview Guide

This guide provides in-depth, production-grade answers to all interview topics, cross-referenced with the architecture and code implemented in this repository.

---

## Table of Contents
1. [Introduction & Project Architecture](#1-introduction--project-architecture)
2. [C# & Object-Oriented Programming (OOPS)](#2-c--object-oriented-programming-oops)
3. [Apache Kafka Core Concepts & Patterns](#3-apache-kafka-core-concepts--patterns)
4. [Kafka, Concurrency & Asynchronous Processing](#4-kafka-concurrency--asynchronous-processing)
5. [C# Collections & Thread Safety](#5-c-collections--thread-safety)
6. [Kafka Message Formats & Serialization](#6-kafka-message-formats--serialization)
7. [Kafka Encryption & Payload Security](#7-kafka-encryption--payload-security)
8. [SQL Database Design for High Throughput](#8-sql-database-design-for-high-throughput)
9. [Database Performance, Bottleneck Analysis & Debugging](#9-database-performance-bottleneck-analysis--debugging)

---

## 1. Introduction / Projects

### Q: Give a brief introduction about yourself.
> **Answer:**  
> "I am a Full-Stack and Backend Engineer specializing in .NET Core (C#), Angular, Microservices architecture, and Event-Driven Systems using Apache Kafka. I design scalable distributed services, resilient event messaging pipelines, and database-driven REST APIs focusing on high performance, thread safety, and clean architecture."

### Q: Explain your major projects and your role in them.
> **Answer:**  
> "In this Zwigy Food Ordering Platform, I built the end-to-end event-driven ordering system. I integrated .NET 9 ASP.NET Web API with Entity Framework Core, SQL Server, and Apache Kafka (KRaft). I implemented asynchronous order lifecycle management (`OrderPlaced`, `OrderClaimed`, `OrderStatusUpdated`), a producer with partition key hashing and idempotence, and a resilient multi-threaded background consumer utilizing `System.Threading.Channels`, `SemaphoreSlim` concurrency throttling, exponential backoff retries, and Dead Letter Queue (DLQ) routing."

---

## 2. C# / OOPS

### Q: What is OOPS and what are its four pillars?
> **Answer:**  
> Object-Oriented Programming (OOPS) is a design paradigm organized around data (objects) and methods rather than linear procedures.
> 1. **Encapsulation:** Bundling data and methods into a single unit while restricting direct access to internal state.
> 2. **Abstraction:** Exposing only essential interface contracts while hiding implementation complexity.
> 3. **Inheritance:** Enabling classes to inherit properties and behaviors from a parent class.
> 4. **Polymorphism:** The ability of different types to respond to the same interface or base method in specialized ways.

### Q: Explain Encapsulation with a C# example in this project.
> **Answer:**  
> Encapsulation protects private state from unauthorized external tampering and bundles behavior together.
> * **Project Example:** In [`AesMessageEncryptionService`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/CryptoHelper.cs), the cryptographic `_key` is stored in a `private readonly byte[]` field. External callers can only invoke `Encrypt()` or `Decrypt()` and cannot directly inspect or corrupt the raw key buffer.

### Q: Explain Inheritance & the `base` keyword.
> **Answer:**  
> Inheritance allows a child class to inherit fields and methods of a parent class.
> * **Project Example:** [`KafkaConsumerBackgroundService`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/KafkaConsumerBackgroundService.cs#L19) inherits from Microsoft's `BackgroundService`. The `base.Dispose()` method is called to allow the base framework class to cleanly release base resources.

### Q: Explain Polymorphism and Parent reference pointing to a Child object.
> **Answer:**  
> * **Interface Polymorphism:** In [`Program.cs`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Program.cs), we register `IKafkaProducerService` with the concrete `KafkaProducerService`. In [`OrderService`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Services/OrderService.cs), we hold a reference of type `IKafkaProducerService`, decoupling the service from the underlying Kafka library.
> * **Runtime Polymorphism:** Overriding `ExecuteAsync(CancellationToken stoppingToken)` from the base `BackgroundService` class.

---

## 3. Kafka

### Q: How have you used Kafka in your projects?
> **Answer:**  
> We use Kafka as an asynchronous event backbone for order status transitions. When an order is placed in [`OrderService.cs`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Services/OrderService.cs#L98), a domain event (`OrderEvent`) is published to topic `zwigy-order-events` with `OrderId` as the partition key. Consumers process these events asynchronously (e.g. notifying restaurants and delivery partners).

### Q: What is a Kafka Offset and `EnableAutoCommit`? Why disable auto-commit?
> **Answer:**  
> * **Offset:** A sequential integer assigned to each message in a partition that identifies its position.
> * **Auto-Commit (`EnableAutoCommit = true`):** Kafka commits offsets periodically on a timer in the background regardless of whether your business logic finished successfully. If the server crashes mid-processing, messages are skipped and lost (**at-most-once** delivery).
> * **Manual Commit (`EnableAutoCommit = false`):** We disable auto-commit in [`KafkaConsumerBackgroundService.cs`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/KafkaConsumerBackgroundService.cs#L75) so offsets are only committed *after* the entire batch finishes processing and database transactions commit (**at-least-once** delivery).

### Q: How do you implement Retry and Dead Letter Queue (DLQ)?
> **Answer:**  
> 1. **Transient Errors (e.g., DB temporary disconnect):** Retry with exponential backoff (`500ms * 2^attempt`).
> 2. **Fatal / Poison Pill Errors (e.g., Corrupted JSON):** Do not retry; immediately publish to `zwigy-order-events-dlq` using [`PublishToDlqAsync`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/KafkaProducerService.cs#L90) so partition consumption is never blocked.

---

## 4. Kafka + Concurrency

### Q: How do you consume Kafka messages at high volume without thread starvation?
> **Answer:**  
> We decouple **Network Polling** from **Worker Processing** using a bounded `System.Threading.Channels.Channel<T>`:
> 1. **Polling Task:** Rapidly calls `consumer.Consume()` and pushes items into the channel.
> 2. **Processing Task:** Batches items from the channel reader and executes them using `Task.WhenAll`.
> 3. **Controlled Concurrency:** We use `SemaphoreSlim(maxDegreeOfParallelism)` inside [`ProcessMessageWithThrottlingAndRetryAsync`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/KafkaConsumerBackgroundService.cs#L140) to limit simultaneous async operations, avoiding thread-pool exhaustion and SQL connection saturation.
> 4. **Backpressure:** The channel is created with `BoundedChannelOptions(100)` and `BoundedChannelFullMode.Wait`. If processing slows down, the channel buffer fills up and naturally halts the polling loop without running out of memory.

---

## 5. C# Collections / Thread Safety

| Collection | Thread-Safe? | Best Used For |
| :--- | :--- | :--- |
| `List<T>` | ❌ No | Local sequential batch buffering within a single thread/worker. Fast and low memory. |
| `ConcurrentQueue<T>` | ✅ Yes | Multi-threaded lock-free FIFO queue. |
| `ConcurrentDictionary<K, V>` | ✅ Yes | High-concurrency lookup caching across parallel threads. |
| `Channel<T>` | ✅ Yes | Asynchronous Producer-Consumer pipelines with backpressure support. |

### Q: Why use `List<T>` inside the batch loop instead of `ConcurrentDictionary`?
> **Answer:**  
> In [`StartBatchProcessingLoop`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/KafkaConsumerBackgroundService.cs#L115), a single consumer worker thread drains items into a `List<T>`. Because only one thread accesses this batch buffer before handing items off to async tasks, `List<T>` provides zero allocation lock-free efficiency.

---

## 6. Kafka Message Format

* **Kafka Storage:** Kafka stores all keys and values as raw `byte[]` arrays. It is data-format agnostic.
* **JSON:** Human readable and flexible, but higher network bandwidth.
* **Avro / Protobuf (Protocol Buffers):** Binary formats with strict schema evolution via Schema Registry. They provide ~70% smaller payloads and faster serialization compared to JSON or XML.
* **XML:** Supported by serializing XML strings to UTF-8 `byte[]`, but rarely chosen over JSON or Protobuf due to verbose tag overhead.

---

## 7. Kafka Encryption / Security

### Q: How do you handle 256-bit encrypted Kafka payloads?
> **Answer:**  
> * Payloads are encrypted using AES-256 (symmetric cipher).
> * The encryption routine generates a dynamic 16-byte Initialization Vector (IV), writes the IV to the first 16 bytes of the output stream, followed by the encrypted ciphertext.
> * **Decryption:** The consumer reads the first 16 bytes as the IV and uses the shared 256-bit AES key to decrypt the remaining ciphertext into UTF-8 JSON.
> * See the working implementation in [`AesMessageEncryptionService`](file:///Users/meet/Documents/Nilima/Angular_dotnet_demo/BE/Messaging/CryptoHelper.cs).
> * **Key Storage:** Keys must never be hardcoded in source control. In production, store keys in **Azure Key Vault**, **AWS Secrets Manager**, or **HashiCorp Vault**.

---

## 8. SQL / Database & High Throughput

### Q: How do you handle 100 Million rows and bulk inserts?
> **Answer:**  
> 1. **Batching:** Collect messages in memory buffers (e.g. 5,000–10,000 rows).
> 2. **`SqlBulkCopy` / Table-Valued Parameters (TVP):** Use `SqlBulkCopy` instead of standard `INSERT` or EF Core `SaveChanges()` to stream data directly into SQL Server storage engines with minimal transaction log overhead.
> 3. **Connection Pooling:** Ensure `Max Pool Size` is tuned and use `SemaphoreSlim` in the background consumer to prevent exceeding max pool limits.
> 4. **Transactional Outbox Pattern:** To guarantee that database updates and Kafka events are consistent without distributed transactions (2PC), write events to an `Outbox` table within the same SQL transaction and relay them to Kafka via a background publisher.

---

## 9. Database Performance / Debugging

### Q: SQL inserts are slow. How do you identify bottlenecks?
> **Answer:**  
> 1. **Dynamic Management Views (DMVs):**
>    * Check wait statistics: `sys.dm_os_wait_stats` (look for `PAGEIOLATCH_SH`, `WRITELOG`, `LCK_M_X`).
>    * Inspect blocking queries: `sys.dm_exec_requests` and `sys.dm_tran_locks`.
> 2. **Index Overhead:** Excessive secondary indexes slow down writes because every `INSERT` must update all index B-Trees. Drop redundant indexes or use staging tables before bulk merging.
> 3. **Transaction Log Bottlenecks:** Disk I/O latency on the `.ldf` log file.
> 4. **Backpressure Between Kafka and SQL:** When incoming Kafka traffic spikes above SQL write capacity, Kafka's distributed log buffers the load safely while consumers use bounded channels to write to SQL at a sustainable rate.
