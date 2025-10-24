# Distributed Calculator System with Vector Clocks

A fault-tolerant distributed calculator system implementing vector clock synchronization, automatic failover, and rollback mechanisms using gRPC and .NET 9.0.

## 🎯 Project Overview

This project demonstrates key distributed systems concepts including:
- **Vector Clock Synchronization** - Causality tracking across distributed nodes
- **Automatic Failover** - High availability through server redundancy
- **Rollback Mechanism** - Transaction recovery on failures
- **CAP Theorem** - AP (Availability + Partition Tolerance) implementation
- **gRPC Communication** - High-performance RPC framework

## 🏗️ Architecture
```
┌─────────────┐
│   Client    │ (Vector Clock: {Client:X})
└──────┬──────┘
       │
   ┌───┴────┬────────┬────────┐
   │        │        │        │
┌──▼──┐  ┌──▼──┐  ┌──▼──┐  ┌──▼──┐
│Srv1 │  │Srv2 │  │Srv3 │  │...  │
└─────┘  └─────┘  └─────┘  └─────┘
(Primary) (Backup) (Backup)
```

### Components

1. **Client** - Sends calculation requests with automatic failover
2. **Servers** - Process calculations with vector clock synchronization
3. **Shared Library** - Vector clock implementation
4. **gRPC Protocol** - HTTP/2 based communication

## 📋 Features

### Operations
- **Square** - Calculate x²
- **Cube** - Calculate x³
- **SlowMultiply** - Multiply two numbers (5-second processing simulation)

### Distributed Systems Features
- ✅ Vector clock causality tracking
- ✅ Automatic server failover
- ✅ Rollback on operation failure
- ✅ Concurrent operation detection
- ✅ Eventually consistent model
- ✅ Fault tolerance (25% random failure simulation)
- ✅ Network partition tolerance
- ✅ Timeout handling (10s for basic ops, 15s for SlowMultiply)

## 🛠️ Technology Stack

- **.NET 9.0** - Core framework
- **gRPC** - Remote procedure calls
- **Protocol Buffers** - Message serialization
- **HTTP/2** - Transport protocol
- **C#** - Programming language

## 📁 Project Structure
```
DistributedCalculator/
├── CalculatorServer/
│   ├── Services/
│   │   └── CalculatorService.cs      # gRPC service implementation
│   ├── Protos/
│   │   └── calculator.proto           # Protocol buffer definitions
│   ├── Program.cs                     # Server startup
│   └── ServerConfig.cs                # Server configuration
├── CalculatorClient/
│   ├── Program.cs                     # Client application with failover
│   └── CalculatorClient.csproj
├── Shared/
│   ├── VectorClock.cs                 # Vector clock implementation
│   └── Shared.csproj
└── DistributedCalculator.sln
```

## 🚀 Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- Windows/Linux/macOS

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/yourusername/distributed-calculator.git
cd distributed-calculator
```

2. **Restore dependencies**
```bash
dotnet restore
```

3. **Build the solution**
```bash
dotnet build
```

### Running the Application

#### Step 1: Start Server 1
Open a terminal:
```bash
cd CalculatorServer
dotnet run -- --serverId Server1 --port 5001
```

#### Step 2: Start Server 2
Open a **new** terminal:
```bash
cd CalculatorServer
dotnet run -- --serverId Server2 --port 5002
```

#### Step 3: Start Server 3
Open a **new** terminal:
```bash
cd CalculatorServer
dotnet run -- --serverId Server3 --port 5003
```

#### Step 4: Start Client
Open a **new** terminal:
```bash
cd CalculatorClient
dotnet run
```

### Expected Output

**Client:**
```
╔════════════════════════════════════════════════╗
║     DISTRIBUTED CALCULATOR CLIENT              ║
╚════════════════════════════════════════════════╝

Available Servers:
  - https://localhost:5001
  - https://localhost:5002
  - https://localhost:5003

Select operation:
  1. Square
  2. Cube
  3. SlowMultiply
  4. Show Vector Clock
  0. Exit

Enter choice: 1
Enter a number to square: 5

🔢 Calculating 5²...
🔄 Trying server: https://localhost:5001
✅ Result: 25
📊 Vector Clock: {Client:1, Server1:1}
```

**Server:**
```
🚀 Starting Server1 on port 5001
[Server1] CalculatorService initialized with VectorClock
✅ Server1 running on https://localhost:5001

[Server1][Square] Received: 5
[Server1][Square] Incoming clock: {Client:1}
[Server1][Square] After merge: {Client:1, Server1:0}
[Server1][Square] After increment: {Client:1, Server1:1}
[Server1][Square] Processing (3247ms delay)...
[Server1][Square] ✓ Result: 5² = 25
[Server1][Square] Final clock: {Client:1, Server1:1}
```

## 🧪 Testing Scenarios

### Test 1: Basic Operation
```
Operation: Square(7)
Expected: Result = 49, Vector Clock synchronized
```

### Test 2: Failover
```
1. Perform operation on Server1 (success)
2. Kill Server1 (Ctrl+C)
3. Perform another operation
Expected: Client automatically switches to Server2
```

### Test 3: Error Handling
```
Operation: Square(-5)
Expected: All servers reject (negative number), rollback performed
```

### Test 4: Long-Running Operation
```
Operation: SlowMultiply(4, 7)
Expected: Takes 5+ seconds, timeout handled, result = 28
```

### Test 5: Vector Clock Synchronization
```
Sequence:
- Square(7) → {Client:1, Server1:1}
- Cube(5) → {Client:2, Server1:2}
- View Clock → Shows complete history
```

## 📊 Vector Clock Example
```
Initial State:
Client: {Client:0}

After Square(7):
Client increments: {Client:1}
Server1 merges + increments: {Client:1, Server1:1}
Client merges: {Client:1, Server1:1}

After Cube(5):
Client increments: {Client:2, Server1:1}
Server1 merges + increments: {Client:2, Server1:2}
Client merges: {Client:2, Server1:2}
```

This demonstrates **causality tracking** - we can determine that Cube(5) happened after Square(7).

## 🔄 Rollback Example
```
1. Current State: {Client:2, Server1:2}
2. SaveState() → Backup to stack
3. Increment() → {Client:3, Server1:2}
4. Operation fails (negative number or server error)
5. Rollback() → Restore to {Client:2, Server1:2}
```

## 🎓 CAP Theorem Implementation

This system implements the **AP (Availability + Partition Tolerance)** model:

| Aspect | Implementation |
|--------|----------------|
| **Availability** ✅ | Automatic failover ensures system always responds |
| **Partition Tolerance** ✅ | Servers operate independently during network issues |
| **Strong Consistency** ❌ | Eventually consistent - clocks merge over time |

### Why AP?

- Calculator operations are **stateless** and **idempotent**
- **Availability is prioritized** - users need immediate responses
- Temporary inconsistency in vector clocks doesn't affect calculation correctness
- Similar to systems like Cassandra, DynamoDB

For comparison, banking systems would use **CP (Consistency + Partition Tolerance)** where strong consistency is critical.

## 🔧 Configuration

### Server Configuration
- **Port**: Configurable via command line (default: 5001, 5002, 5003)
- **Server ID**: Unique identifier for each server instance
- **Protocol**: HTTP/2 with HTTPS
- **Timeout**: Configurable in client

### Client Configuration
- **Server URLs**: List of available servers
- **Timeout**: 10s (default operations), 15s (SlowMultiply)
- **Retry Policy**: Try all servers sequentially

### Vector Clock
- **Node ID**: Unique identifier per node
- **History Stack**: For rollback functionality
- **Merge Strategy**: Maximum value per key

## 🐛 Error Handling

The system handles multiple error scenarios:

1. **Server Unavailable** - Connection refused/timeout
   - Action: Try next server
   
2. **Business Logic Error** - Negative numbers
   - Action: Rollback, try next server
   
3. **Random Failure** - 25% simulation rate
   - Action: Rollback, try next server
   
4. **Timeout** - Operation exceeds limit
   - Action: Cancel, try next server
   
5. **All Servers Failed**
   - Action: Display error, maintain consistent state

## 📈 Performance Characteristics

- **Operation Latency**: 2-5 seconds (simulated processing)
- **SlowMultiply Latency**: 5 seconds (fixed)
- **Failover Time**: < 1 second
- **Rollback Time**: Instant (in-memory operation)
- **Vector Clock Overhead**: O(n) where n = number of nodes

## 🔐 Security

- **HTTPS** - All communications encrypted
- **Certificate Validation** - Development mode accepts all certificates
- **No Authentication** - Demo purposes only

**⚠️ Production Deployment:** Implement proper certificate management and authentication.

## 🚧 Limitations & Future Enhancements

### Current Limitations
- No load balancing (failover only)
- No server-to-server synchronization
- In-memory state (not persistent)
- Development certificates only

### Potential Enhancements
- [ ] Load balancing (round-robin)
- [ ] Persistent storage for vector clocks
- [ ] Server-to-server gossip protocol
- [ ] Advanced operations (division, modulo, power)
- [ ] Circuit breaker pattern
- [ ] Distributed tracing (OpenTelemetry)
- [ ] Monitoring and metrics (Prometheus)
- [ ] Configuration management (appsettings.json)
